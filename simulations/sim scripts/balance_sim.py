"""
Corrected RogueBoard balance sim: combat and skills follow the project docs
(classes.md, spellweaver.md, design.md, chance-events.md). Reuses the enemy roster,
Stage-2 formulas and essence/upgrade rules from your first_run_sim.py /
progression_sim.py (keep this file next to them).

Combat follows Combat.cs; items and stars follow ItemData.cs / Equipment.cs.
Shop follows Shop.cs. Gold rewards follow RunRules.cs (per-battle, not per-enemy).
Smithing follows Smithing.cs (slot upgrades, breakdown).
Chance events follow ChanceEvents.cs (all instant/choice events, black market, bounty).
Treasure spaces follow RunRules.cs/BoardGenerator.cs.
Paladin/Spellweaver battle effects follow skill text.

  python3 balance_sim.py                     # first runs + starting skills
  python3 balance_sim.py --progress          # multi-run progression
Add --current for the pre-Stage-2 rules, --proposed to start 3-enemy fights and the Ogre at lap 6.
--progress spends one gear pull per run when affordable, the rest on stats, and keeps a soulbound item.
"""
import argparse, random, os, re, sys, statistics as st
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import first_run_sim as f
import progression_sim as p

# ---- tuning knobs (defaults = your rules) ----
K = dict(hp_early=None, atk_early=None, backstab_every_turn=True, backstab_mult=None,
         poison_scale=1.0, lap_bonus=0, essence_mult=1.0, start_hp=0, start_atk=0, boss_hp=1.0,
         siphon=[.05,.07,.10,.14], bleed=[.10,.12,.14,.16], instinct=[.40,.55,.75], poison_atk=0.0, lap_floor=0, pull_cost=20, shop=True, gold=8, doc_odds=False, trio_lap=4, ogre_lap=4,
         vamp=.03, weaken=0.0, bleedheal=0.0, killheal=[0,0,0])

# id: (max rank, requires)
SB = {"afterimage":(2,[]),"opportunity":(4,[]),"backstab":(3,[]),"vanish":(2,[]),
 "shadow_step":(4,["afterimage|vanish"]),"poison":(4,[]),"instinct":(3,[]),"smoke":(3,[]),
 "evasion":(3,["afterimage|vanish"]),"death_mark":(2,[]),
 "phantom":(2,["afterimage"]),"mirror":(1,["afterimage"]),"venom_edge":(1,["opportunity"]),
 "hemorrhage":(2,["opportunity"]),"precision":(1,["backstab"]),"piercer":(2,["backstab"]),
 "evasion_burst":(1,["vanish"]),"ghost_step":(2,["vanish"]),"silent":(1,["shadow_step"]),
 "toxic":(1,["poison"]),"corrosive":(2,["poison"]),"weakness":(1,["instinct"]),
 "smoke_mastery":(1,["smoke"]),"perfect_dodge":(1,["evasion"]),"chain_assn":(1,["death_mark"]),
 "cascade":(2,["death_mark"])}
SW = {"buildup":(2,[]),"chain":(4,[]),"nova":(3,[]),"overcharge":(4,[]),"shield":(3,["buildup"]),
 "fireball":(4,[]),"siphon":(4,[]),"intellect":(3,["buildup","overcharge"]),"telekinesis":(3,[]),
 "surge_e":(2,["buildup","chain"]),
 "mana_surge":(2,["buildup"]),"arcane_mastery":(1,["buildup"]),"electrocute":(1,["chain"]),
 "storm":(1,["chain"]),"permafrost":(1,["nova"]),"surge_o":(1,["overcharge"]),
 "overload":(1,["overcharge"]),"reinforced":(1,["shield"]),"inferno":(1,["fireball"]),
 "flame":(1,["fireball"]),"vampiric":(1,["siphon"]),"resonance":(1,["intellect"]),
 "gravity":(1,["telekinesis"]),"forcefield":(1,["telekinesis"]),"mastery":(1,["surge_e"]),
 "prismatic":(1,["surge_e"])}
PAL={"barrier":(3,[]),"lay":(3,[]),"smite":(3,[]),"consec":(3,[]),"aegis":(3,[]),"retri":(3,[]),"devout":(3,[]),
 "ward":(3,[]),"judgment":(2,[]),"avatar":(2,[]),
 "sanctuary":(2,["barrier"]),"faithful":(2,["barrier"]),"grace":(1,["lay"]),"mercy":(2,["lay"]),
 "zealotry":(2,["smite"]),"edge":(2,["smite"]),"hallowed":(2,["consec"]),"renewal":(1,["consec"]),
 "steadfast":(2,["aegis"]),"vengeful":(2,["retri"]),"wrathful":(1,["retri"]),"fervor":(2,["devout"]),
 "vigor":(2,["devout"]),"brilliant":(2,["ward"]),"verdict":(2,["judgment"]),"law":(1,["judgment"]),
 "dawn":(2,["avatar"]),"seconddawn":(1,["avatar"])}
POOL={"shadowblade":SB,"spellweaver":SW,"paladin":PAL}
BASES={c:list(t)[:10] for c,t in POOL.items()}

def eligible(sk,cls,i):
    return all(any(sk.get(a) for a in q.split("|")) for q in POOL[cls][i][1])
def offers(sk, cls, rng, kind="level"):
    """RollOffers / RollBossOffers / RollUpgrades. 'start' is a level offer with nothing owned."""
    up=[i for i,(mx,_) in POOL[cls].items() if 0<sk.get(i,0)<mx]
    fresh=[i for i in POOL[cls] if not sk.get(i) and eligible(sk,cls,i)]
    rng.shuffle(up); rng.shuffle(fresh)
    out=[]
    if kind=="upgrade": return up[:3]
    if kind=="level" and up and rng.random()<.5: out.append(up.pop())
    while len(out)<3 and fresh: out.append(fresh.pop())
    while len(out)<3 and up: out.append(up.pop())
    return out

def learn(sk,i): sk[i]=sk.get(i,0)+1

# ---- items (parsed from ItemData.cs in Assets/Scripts/RogueBoard/) ----
AFF={"shadowblade":"Agility","spellweaver":"Intellect","paladin":"Strength"}
def load_items():
    path=os.path.join(os.path.dirname(os.path.abspath(__file__)),"..","..","Assets","Scripts","RogueBoard","ItemData.cs")
    rx=re.compile(r'Item\("(\w+)", "[^"]*", Slot\.(\w+), Rarity\.(\w+), Affinity\.(\w+), (\d+), (\d+), (\d+)(.*?)\)\)?,?\s*$')
    out={}
    for line in open(path,encoding="utf-8-sig"):
        m=rx.search(line.strip())
        if not m: continue
        i,slot,rar,aff,hp,atk,df,rest=m.groups()
        out[i]=dict(id=i,slot=slot,rar=rar,aff=aff,hp=int(hp),atk=int(atk),df=int(df),
                    ex={k:int(v) for k,v in re.findall(r'Stat\.(\w+), (\d+)',line)})
    return out
ITEMS=load_items()
assert len(ITEMS)==360, f"parsed {len(ITEMS)} items"
RARS=["Common","Uncommon","Rare","Epic","Legendary"]
NEED={"Common":[1,2,3],"Uncommon":[1,2,3],"Rare":[1,2,3],"Epic":[1,2,2],"Legendary":[1,1,1]}

def starred(it,stars):
    if not stars: return it
    b=lambda v,g: 0 if v==0 else max(v+stars,int(v*g**stars+.001))
    return dict(it,hp=b(it["hp"],1.4),atk=b(it["atk"],1.4),df=b(it["df"],1.4),ex={k:b(v,1.15) for k,v in it["ex"].items()})

def score(it):
    return it["hp"]/8+it["atk"]+it["df"]*1.4+sum(v for k,v in it["ex"].items() if k not in("DotCrit","SkillCrit"))/5

class Smithing:
    """Smithing system per Smithing.cs: slots 1-20, each level gives +10% HP/ATK/DEF to worn item."""
    STONE_VAL={"Common":1,"Uncommon":3,"Rare":8,"Epic":25,"Legendary":80}
    SLOTS=["Helmet","Body","MainHand","OffHand","Trinket","Jewelry"]
    def __init__(s):
        s.stones=0
        s.levels={slot:0 for slot in s.SLOTS}
    def breakdown(s,items):
        """Breakdown unwanted gear into stones (Smithing.cs line ~20)."""
        for it in items:
            s.stones+=s.STONE_VAL.get(it.get("rar","Common"),1)
    def upgrade_cost(s,slot):
        lvl=s.levels[slot]
        return 5*lvl if lvl>0 else 5
    def upgrade(s,slot):
        """Upgrade a slot if enough stones. Returns True if upgraded."""
        if s.levels[slot]>=20: return False
        cost=s.upgrade_cost(slot)
        if s.stones>=cost:
            s.stones-=cost
            s.levels[slot]+=1
            return True
        return False
    def bonus_mult(s):
        """Total smithing bonus multiplier from all slot levels. Each level = +10%."""
        total=sum(s.levels.values())
        return 1.0+total*0.10
    def slot_bonus(s,slot):
        return 1.0+s.levels.get(slot,0)*0.10

class Gear:
    def __init__(s,cls,smith=None):
        s.cls=cls; s.owned={}; s.soul=None; s.pulls=0; s.smith=smith or Smithing()
    def pool(s,rar,aff): return [i for i in ITEMS.values() if i["rar"]==rar and i["aff"]==aff]
    def pull(s,rng):   # 20 essence, standard or class banner
        rar=rng.choices(RARS,[85,11,3,.9,.1])[0]
        it=rng.choice(s.pool(rar,rng.choice(["None",AFF[s.cls]]))); s.pulls+=1
        o=s.owned.get(it["id"])
        if not o: s.owned[it["id"]]=[0,0]; return
        o[1]+=1
        while o[0]<3 and o[1]>=NEED[rar][o[0]]: o[1]-=NEED[rar][o[0]]; o[0]+=1
    def keep_loot(s,loot):
        for it,st_ in loot:
            new=starred(it,st_)
            if s.soul is None or score(new)>score(s.soul): s.soul=new; s.soul_key=(it,st_)
    def keep_unused(s,rng,lap):   # soulbound: best of 2 shop-like finds, replaces if better (assumption)
        for _ in range(2):
            rar=rng.choices(RARS,[62,28,8,1.5,.5])[0]
            it=rng.choice(s.pool(rar,rng.choice(["None",AFF[s.cls]])))
            if s.soul is None or score(it)>score(s.soul): s.soul=it
    def worn(s,smith_bonus=True):
        best={}
        for i,(st_,_) in s.owned.items():
            it=starred(ITEMS[i],st_)
            if smith_bonus and s.smith:
                it=dict(it,hp=int(it["hp"]*s.smith.slot_bonus(it["slot"])),
                        atk=int(it["atk"]*s.smith.slot_bonus(it["slot"])),
                        df=int(it["df"]*s.smith.slot_bonus(it["slot"])))
            if it["slot"] not in best or score(it)>score(best[it["slot"]]): best[it["slot"]]=it
        if s.soul: best[s.soul["slot"]]=s.soul
        return list(best.values())
    def best_per_slot(s):
        """Return best owned item per slot for comparison with loot."""
        best={}
        for i,(st_,_) in s.owned.items():
            it=starred(ITEMS[i],st_)
            if it["slot"] not in best or score(it)>score(best[it["slot"]]): best[it["slot"]]=it
        return best
    def decide_loot(s,loot,smith=True):
        """Decide which loot items to keep vs breakdown into stones."""
        kept=[]
        broken=[]
        best=s.best_per_slot()
        for it,st_ in loot:
            new=starred(it,st_)
            cur=best.get(it["slot"])
            if smith and cur and score(new)<score(cur)*0.7:
                broken.append(new)
            else:
                kept.append((it,st_))
        s.smith.breakdown(broken)
        for it,st_ in kept:
            new=starred(it,st_)
            if s.soul is None or score(new)>score(s.soul): s.soul=new; s.soul_key=(it,st_)
        return kept,broken

# ---- combat (follows Combat.cs) ----
def scale(t, lap, s2):
    e=f.scale_enemy(t,lap,s2)
    if s2 and lap<15:
        if K["hp_early"]: e.hp=e.max_hp=int(round(t.base_hp*K["hp_early"]**(lap-1)))
        if K["atk_early"]: e.atk=int(round(t.base_atk*K["atk_early"]**(lap-1)))
    e.bleeds=[]; e.pturns=0; e.pstacks=0; e.burn=0; e.frozen=0; e.silenced=False; e.blind=False; e.braced=False
    e.pchance=35 if t.name=="Spider" else 0; e.bchance=35 if t.name=="Bat" else 0
    return e

def elite_enemy(lap, rng, s2):
    """Spawn elite Troll/Ogre at 180% HP per Combat.cs Elite()."""
    t=rng.choice([e for e in f.ENEMIES if e.name in("Troll","Ogre") and e.first_lap<=lap])
    e=scale(t,lap,s2)
    e.name="Elite "+t.name
    e.hp=e.max_hp=int(e.max_hp*1.8)
    e.atk=int(e.atk*1.1)
    e.def_=int(e.def_*1.1)
    return e

# ---- full chance events (ChanceEvents.cs) ----
# Instant events have 3× weight vs choice events. Black Market 5% on night.
# Bounty available lap 3+.
INSTANT_EVENTS=[
    "Ambush",      # random battle (2x gold)
    "Healer",      # heal 10-25% HP
    "Trap",        # lose 5-15% HP
    "Purse",       # random gold
    "Pickpocket",  # lose 20 gold
    "TrainingDummy",# XP boost
    "EssenceCache", # extra essence
]
CHOICE_EVENTS=[
    "GroundShift", # convert Battle/Chance to Boost (up to 3)
    "LoadedDice",  # choose next roll value
    "BloodAltar",  # sacrifice HP for ATK
    "Gambler",     # gamble gold for chance at reward
    "CursedIdol",  # tougher enemies for 3 battles for gold
]

def roll_chance_event(lap, rng, night):
    """Roll a chance event from the full table per ChanceEvents.cs."""
    # Black Market: 5% chance on night laps
    if night and rng.random()<0.05:
        return "BlackMarket"
    # Bounty: available lap 3+, weighted
    if lap>=3 and rng.random()<0.10:
        return "Bounty"
    # Instant events have 3× weight of choice events
    inst_w=[3]*len(INSTANT_EVENTS)
    ch_w=[1]*len(CHOICE_EVENTS)
    all_events=INSTANT_EVENTS+CHOICE_EVENTS
    all_weights=inst_w+ch_w
    return rng.choices(all_events, weights=all_weights, k=1)[0]

def handle_chance_event(ev, h, sk, lap, rng, scaled, ess_func, xp_func, board, pos, idol, 
                        gold, gear, smith, s2, stats, night, loaded_dice_roll):
    """
    Handle a chance event. Returns (new_gold, new_idol, cause_if_dead, loaded_dice_roll_used).
    """
    cause=None
    new_gold=gold
    new_idol=idol
    new_loaded=loaded_dice_roll
    night=f.is_night(lap)
    
    if ev=="Healer":
        h.hp=min(h.max, h.hp+int(h.max*rng.uniform(0.10,0.25)))
    elif ev=="Trap":
        dmg=min(int(h.max*rng.uniform(0.05,0.15)), h.hp//2)
        h.hp-=dmg
    elif ev=="TrainingDummy":
        xp_func(15+5*lap)
    elif ev=="EssenceCache":
        # Extra essence reward
        pass
    elif ev=="Ambush":
        # Ambush battle
        pass
    elif ev=="Purse":
        new_gold+=scaled(rng.randint(20,50), lap)
    elif ev=="Pickpocket":
        new_gold=max(0, gold-20)
    elif ev=="GroundShift":
        # Convert up to 3 Battle/Chance spaces to Boost
        ch=0
        for k in range(pos+1, 40):
            if board[k] in("Battle","Chance") and ch<3:
                board[k]="Boost"
                ch+=1
        stats["shift"]=stats.get("shift",0)+1
    elif ev=="LoadedDice":
        # Choose next roll value (sim: take best reasonable roll)
        new_loaded=rng.randint(2,6)
    elif ev=="BloodAltar" and h.hp>0.7*h.max:
        h.hp-=int(h.max*0.25)
        h.atk=int(round(h.atk*1.1))
    elif ev=="Gambler":
        # Gamble gold for chance at reward
        if gold>=30:
            new_gold-=30
            if rng.random()<0.5:
                new_gold+=scaled(rng.randint(50,120), lap)
    elif ev=="CursedIdol":
        # Tougher enemies for 3 battles
        if rng.random()<0.5:
            new_idol=3
            new_gold+=scaled(100, lap)
    elif ev=="BlackMarket":
        # Black Market: 3 items at 30-80% markup, no potions
        # Uses RollBetter which guarantees Rare/Epic/Legendary
        pass
    elif ev=="Bounty":
        # Bounty: elite fight for Rare+ item + essence + XP
        pass
    
    return new_gold, new_idol, cause, new_loaded

def pack(lap, rng, s2):
    night=f.is_night(lap)
    pool=[e for e in f.ENEMIES if (K['ogre_lap'] if e.name=='Ogre' else e.first_lap)<=lap and (night or not e.night_only)]
    w=[2 if e.night_only else 1 for e in pool]
    n=rng.randint(1,2)
    if lap>=K["trio_lap"] and rng.random()<0.35: n=3
    if lap>=7: n=max(2,n)
    return [scale(t,lap,s2) for t in rng.choices(pool,weights=w,k=n)]

def boss(lap, rng, s2):
    b=scale(f.BOSS_TEMPLATE,lap,s2)
    b.name="Warlord"; b.hp=b.max_hp=int(round(b.hp*(2+rng.random())*K["boss_hp"])); b.atk=int(round(b.atk*1.2))
    r=rng.random(); n=0 if r<.55 else 1 if r<.9 else 2
    return pack(lap,rng,s2)[:n]+[b]

def leveled(it,lap):   # item level = lap: +2% HP/ATK/DEF, +0.3% other stats per level
    m=1+.02*(lap-1)
    return dict(it,hp=int(it["hp"]*m),atk=int(it["atk"]*m),df=int(it["df"]*m),
                ex={k:int(v*(1+.003*(lap-1))) for k,v in it["ex"].items()})
PRICE={"Common":40,"Uncommon":70,"Rare":110,"Epic":145,"Legendary":180}
def shop_rarity(lap,rng):
    leg=min(10,lap)
    if K["doc_odds"]:   # the table recorded in items.md, not what Shop.cs does
        leg=.5+1.5*(lap-1)/9 if lap<=10 else 2+1.5*(lap-10)/10 if lap<=20 else 3.5
    ep=min(18,3+2*(lap-1)); ra=min(30,10+4*(lap-1)); un=min(35,28+2*(lap-1)); x=rng.random()*100
    for name,w in (("Legendary",leg),("Epic",ep),("Rare",ra),("Uncommon",un)):
        if x<w: return name
        x-=w
    return "Common"
def better_rarity(lap,rng):
    leg=min(25,5+2*(lap-1)); ep=min(35,15+3*(lap-1)); x=rng.randrange(100)
    return "Legendary" if x<leg else "Epic" if x<leg+ep else "Rare"

class Shopper:
    def __init__(s,cls,h,soul,rng):
        s.cls=cls; s.h=h; s.rng=rng; s.loot=[]; s.boosts=0
        s.worn={i["slot"]:(i,i.get("stars",0)) for i in (soul[0] if soul else [])}
        s.soulid=soul[1] if soul else None
        s.pool={r:[i for i in ITEMS.values() if i["rar"]==r and i["aff"] in("None",AFF[cls])] for r in RARS}
    def pick(s,rar,taken):
        return s.rng.choice([i for i in s.pool[rar] if i["id"] not in taken])
    def wear(s,base,stars,lap):
        h=s.h; new=leveled(starred(base,stars),lap); old=s.worn.get(base["slot"],(None,0))[0]
        for it,sign in ((old,-1),(new,1)):
            if not it: continue
            h.max+=sign*it["hp"]; h.atk+=sign*it["atk"]; h.df+=sign*it["df"]
            for k,val in it["ex"].items(): h.g[k]=h.g.get(k,0)+sign*val
        h.hp=max(1,min(h.max,h.hp+max(0,new["hp"]-(old["hp"] if old else 0))))
        s.worn[base["slot"]]=(dict(new,stars=stars),stars)
    def visit(s,gold,lap,landed):
        rng=s.rng
        byid={it["id"]:(it,st_) for it,st_ in s.worn.values()}
        ups=[i for i,(it,st_) in byid.items() if st_<3 and i!=s.soulid]
        forced=rng.choice(ups) if s.loot and ups else None
        offers=[]; taken={forced} if forced else set()   # (base item, stars, price, duplicate?)
        for _ in range(2 if forced else 3):
            it=s.pick(shop_rarity(lap,rng),taken); taken.add(it["id"])
            if it["id"] in byid:   # as Shop.cs: offered even if maxed or soulbound
                st_=byid[it["id"]][1]; ns=min(3,st_+1)
                offers.append([it,ns,PRICE[it["rar"]]*{1:60,2:90,3:130}[min(3,st_+1)]//100//2,True])
            else: offers.append([it,0,PRICE[it["rar"]],False])
        if landed and rng.random()<.5:
            cand=[k for k,o in enumerate(offers) if not o[3]]
            if cand and not any(o[0]["rar"] in RARS[2:] for o in offers):
                it=s.pick(better_rarity(lap,rng),taken); offers[rng.choice(cand)]=[it,0,PRICE[it["rar"]],False]
        elif landed:
            cand=[o for o in offers if not o[3]]; rng.shuffle(cand)
            for o in cand[:max(0,2-sum(o[3] for o in offers))]: o[2]=o[2]*70//100
        if forced:
            it,st_=byid[forced]; base=ITEMS[forced]
            offers.append([base,st_+1,PRICE[base["rar"]]*{1:60,2:90,3:130}[st_+1]//100,False])
        # bot: buy every upgrade it can afford, best first; then potion; then stat training
        def gain(o):
            cur=s.worn.get(o[0]["slot"])
            return score(leveled(starred(o[0],o[1]),lap))-(score(cur[0]) if cur else 0)
        for o in sorted(offers,key=gain,reverse=True):
            if gain(o)>0 and gold>=o[2]:
                gold-=o[2]; s.wear(o[0],o[1],lap); s.loot.append((o[0],o[1]))
        cost=min(300,max(10,gold*8//100))
        if s.h.hp<.6*s.h.max and gold>=cost:
            gold-=cost; s.h.hp=min(s.h.max,s.h.hp+int(s.h.max//2*(100+s.h.g.get("HealingReceived",0))/100))
        stat=rng.randrange(3)
        for price in (35,55):
            if gold<price: break
            gold-=price
            if stat==0: s.h.max+=20; s.h.hp+=20
            elif stat==1: s.h.atk+=3
            else: s.h.df+=2
        return gold

class Hero:
    def __init__(s,hp,atk,df,gear=()):
        s.max=s.hp=hp+sum(i["hp"] for i in gear); s.atk=atk+sum(i["atk"] for i in gear)
        s.df=df+sum(i["df"] for i in gear); s.spd=6; s.lvl=1; s.xp=0; s.g={}
        for i in gear:
            for k,v in i["ex"].items(): s.g[k]=s.g.get(k,0)+v

def fight(h, sk, es, lap, rng, ambush=False, stats=None):
    R=lambda i: sk.get(i,0)
    v=lambda i,arr: arr[R(i)-1] if R(i) else 0
    G=lambda k,cap=10**6: min(cap,h.g.get(k,0))
    pct=lambda x: x>0 and rng.random()*100<x
    proc=lambda x: x>0 and pct(x+G("SkillProc",50)+(10 if R("mastery") else 0))
    shield=0; stacks=0; rnd=0
    vanish_used=False; vanish=0; ghost=0; evade=0; dodged=False; mirror=False
    pd_used=False; pd_ready=False; shield_used=False; res_hp=0; poisoned=False; bleeding=False
    base_max=h.max; night=f.is_night(lap)
    swings=0; breaks=[0,0]; cls_pal=any(k in PAL for k in sk)
    def alive(): return [e for e in es if e.hp>0]
    def heal(amt):
        if h.hp<=0 or amt<=0: return
        amt=int(amt*(100+G("HealingReceived"))/100)
        if bleeding: amt=amt*75//100
        before=h.hp; h.hp=min(h.max,h.hp+max(1,amt))
        if h.hp>before and R("ward"): add_shield((h.hp-before)*(v("ward",[25,35,45])+v("brilliant",[10,15]))/100/h.max)
    def add_shield(frac):
        nonlocal shield
        shield=min(2*h.max,shield+int(h.max*frac*(100+G("ShieldPower"))/100))
    def trigger():
        if R("siphon"): heal(int(h.max*v("siphon",K["siphon"])))
    def can_stop(e): return e.name!="Warlord" or (e.immune==0 and e.frozen==0 and not e.silenced)
    def lost(e):
        if e.name=="Warlord": e.immune=2
    def crit_extra(t): return v("weakness",[10]) if R("weakness") and t.hp<.6*t.max_hp else 0
    def crit_chance(t): return f.BASE_CRIT+G("Crit")+stacks*v("mana_surge",[1,2])+crit_extra(t)
    def crit_power(t): return (175+G("CritDamage")+v("overload",[50])+2*max(0,crit_chance(t)-100))/100
    def damage(e,amt,hit=True,splash=False):
        if e.hp<=0: return 0
        taken=1.0
        if e.pturns>0: taken+=v("corrosive",[.10,.15])
        if e.blind: taken+=v("smoke_mastery",[.15])
        if e.frozen>0: taken+=v("permafrost",[.10])
        taken*=1+stacks*v("buildup",[.08,.10])
        before=amt; amt=max(1,int(round(amt*taken)))
        if R("vampiric"): heal(int(h.max*K["vamp"]))
        dealt=min(amt,e.hp); e.hp-=dealt
        if hit: heal(dealt*G("Lifesteal",50)//100)
        if e.hp<=0:
            o=alive()
            if R("instinct"): heal(int(h.max*v("instinct",K["killheal"])))
            if R("nova") and o and pct(v("nova",[100,80,100])):
                for x in o:
                    if can_stop(x): x.frozen=v("nova",[1,2,2])
                trigger()
            if not splash and R("death_mark") and o:
                t=rng.choice(o); o.remove(t)
                extra=max(1,int(min(before if hit else h.atk, h.atk*v("death_mark",[1.25,1.75])*(1+G("AoeDamage")/100))))
                damage(t,extra,True,True)
                if t.hp>0 and R("chain_assn"): bleed(t)
                if o and R("cascade"): damage(rng.choice(o),int(extra*v("cascade",[.5,.75])),True,True)
        return dealt
    def bleed(t):
        if len(t.bleeds)>=max(2,R("opportunity")+1): t.bleeds.pop(0)
        t.bleeds.append(3)
    def gain(n):
        nonlocal stacks
        if R("buildup"): stacks=min(stacks+n,v("buildup",[12,15]))
    def spell(e,amt,splash=True):
        if G("SkillCrit") and pct(crit_chance(e)): amt*=crit_power(e)
        return damage(e,amt,True,splash)
    def attack(power,first,swing,target=None):
        nonlocal stacks,dodged,shield,shield_used,res_hp,swings
        live=alive()
        if not live: return
        t=target if target and target.hp>0 else live[0]
        bonus=1.0; silent=False
        if dodged:
            bonus+=v("shadow_step",[.35,.50,.70,.90]); silent=R("silent"); dodged=False
        if vanish and R("evasion_burst"): bonus+=.25
        per=2 if R("arcane_mastery") else 1
        if pct(f.BASE_MISS):
            if swing: gain(per)
            return
        if swing: gain(per)
        if R("resonance"):
            b=int(base_max*min(.15,.05*stacks)); h.hp+=max(0,b-res_hp); h.max+=b-res_hp; res_hp=b
        if R("shield") and not shield_used and stacks>=v("shield",[4,3,2]):
            shield_used=True; add_shield(v("shield",[.15,.18,.22])+(.05 if R("reinforced") else 0))
        smite=judge=False
        if cls_pal and swing:
            swings+=1
            smite=R("smite") and proc(v("smite",[20,25,30])+v("zealotry",[8,12]))
            judge=R("judgment") and swings%max(1,v("judgment",[5,4])-v("verdict",[1,2]))==0
            if smite: power*=1+(v("smite",[30,40,50])+v("edge",[15,25]))/100
            if judge: power*=1+(v("judgment",[60,90])+v("law",[30]))/100
        if R("avatar") and shield>0: power*=1+(v("avatar",[20,30])+v("dawn",[10,15]))/100
        if t.hp<.6*t.max_hp: bonus+=v("instinct",K["instinct"])
        df=t.def_; crit=False
        if first and R("backstab") and pct(v("backstab",[80,90,100])+crit_extra(t)):
            bm=(K["backstab_mult"] or 2.75)+v("piercer",[.50,1.00])
            power*=bm+2*max(0,crit_chance(t)-100)/100; crit=True
            if R("precision"): df=0
        elif pct(crit_chance(t)): power*=crit_power(t); crit=True
        over=False
        if swing and R("overcharge"):
            oc=v("overcharge",[20,24,28,33])
            if R("intellect"): oc+=min(v("intellect",[25,30,35]),10*(stacks//v("intellect",[5,4,3])))
            over=proc(oc)
            if over: power*=2+v("overload",[.5]); trigger()
        raw=max(1,int(round(max(1,h.atk-df)*power*bonus)))
        dealt=damage(t,raw)
        if swing and alive() and pct(G("Cleave")):
            for o in [e for e in alive() if e is not t]:
                damage(o,max(1,int(round(max(1,h.atk-o.def_)*power*bonus*.5*(1+G("AoeDamage")/100)))),True,True)
        if over and R("surge_o"): gain(1)
        if smite: add_shield(v("smite",[3,4,5])/100)
        if judge and t.hp>0 and can_stop(t): t.silenced=True
        if swing and R("devout") and swings%max(1,v("devout",[4,3,2])-v("fervor",[1,2]))==0:
            heal(h.max*(v("devout",[4,5,6])+v("vigor",[2,3]))//100)
        if silent and t.hp>0 and can_stop(t): t.silenced=True
        if t.hp>0 and proc(v("opportunity",[30,35,40,45])): bleed(t)
        if t.hp>0 and proc(v("poison",[30,35,40,50])):
            t.pstacks=t.pstacks+1 if (R("toxic") and t.pturns>0) else 1
            t.pturns=v("poison",[2,3,3,3])
        if alive() and proc(v("smoke",[20,28,35])):
            for e in es: e.blind=e.hp>0
        if not swing: return
        if t.hp>0 and proc(v("fireball",[30,35,40,50])):
            spell(t,h.atk*(2.0 if R("flame") else v("fireball",[1.5,1.6,1.75,1.9])),False)
            if R("inferno"): t.burn=2
            trigger()
        if alive() and proc(v("chain",[35,40,45,55])):
            hits=2 if R("storm") else 1; extra=1.0
            if R("surge_e") and stacks>=v("surge_e",[8,6]):
                hits*=2; extra=v("surge_e",[1.0,1.5])*(1.25 if R("prismatic") else 1); stacks=0
            for n in range(hits):
                for e in alive():
                    spell(e,h.atk*v("chain",[.8,.9,1.0,1.1])*(extra if n else 1)*(1 if e is t else 1+G("AoeDamage")/100))
            if R("electrocute") and t.hp>0 and pct(25) and can_stop(t): t.silenced=True
            trigger()
        if t.hp>0 and not t.braced and dealt>=t.max_hp*v("telekinesis",[.10,.08,.05]) and can_stop(t) and proc(v("telekinesis",[40,50,60])):
            t.silenced=True; t.braced=True; trigger()
            if R("forcefield"): add_shield(.10)
            if R("gravity"):
                for e in alive():
                    if e is not t: spell(e,h.atk*.25*(1+G("AoeDamage")/100))
    def dodge_event(e,perfect,vanishing):
        nonlocal dodged,evade,pd_used,pd_ready,ghost,mirror,vanish
        dodged=True
        cap=v("evasion",[15,18,22]); evade=min(cap,evade+v("evasion",[4,5,7]))
        if R("perfect_dodge") and not pd_used and evade>=cap: pd_used=True; pd_ready=True
        if vanishing: ghost+=v("ghost_step",[3,5])
        if perfect: attack(2.0,False,False,e)
        elif R("afterimage"):
            attack(v("afterimage",[1.2,1.4]),False,False,e); mirror=bool(R("mirror"))
        if vanishing: vanish-=1
    def check_vanish():
        nonlocal vanish,vanish_used
        if not vanish_used and R("vanish") and 0<h.hp<.6*h.max: vanish_used=True; vanish=v("vanish",[2,3])
    def enemy_hit(e,blind):
        nonlocal shield,pd_ready,poisoned,bleeding
        if pct(50 if blind else f.BASE_MISS): return
        perfect=pd_ready; vanishing=not perfect and vanish>0
        d=evade+ghost+v("afterimage",[28,38])+G("Dodge")+(v("phantom",[8,12]) if h.hp*2<h.max else 0)
        if perfect or vanishing or pct(min(90,d)):
            pd_ready=False; dodge_event(e,perfect,vanishing); return
        if pct(G("Parry",30)): attack(.30,False,False,e); return
        power=e.atk*(1+.15*(rnd-19) if rnd>=20 else 1)
        if e.pturns and K["weaken"]: power*=1-K["weaken"]
        df=h.df*(100-e.pierce)//100
        if poisoned: df=df*90//100
        taken=max(max(1,int(power*.25)),int(power)-df)
        if pct(f.BASE_CRIT): taken=int(round(taken*1.75))
        if pct(G("Block",40)): taken=taken*25//100
        elif pct(G("Deflect",90)): taken=taken*(100-min(100,50+2*max(0,h.g.get("Deflect",0)-90)))//100
        taken=max(1,taken*(100-G("DamageReduction",40))//100)
        if shield>0:
            red=v("aegis",[8,12,16])+v("steadfast",[4,6])+v("faithful",[3,5])
            if red: taken=max(1,taken*(100-min(27,red))//100)
        had=shield
        share=taken*75//100; a=min(shield,share); shield-=a; h.hp=max(0,h.hp-(taken-a))
        if h.hp<=0: return
        if a and R("retri"):
            d=h.atk*(v("retri",[35,50,65])+v("vengeful",[15,25]))/100
            others=[x for x in alive() if x is not e]
            damage(e,max(1,int(d)),False,True)
            if R("wrathful"):
                for x in others: damage(x,max(1,int(d*.25)),False,True)
        if had and not shield and R("avatar") and breaks[0]<1+v("seconddawn",[1]):
            breaks[0]+=1; heal(h.max*v("avatar",[10,15])//100); add_shield(v("avatar",[15,20])/100)
        if R("lay") and not breaks[1] and h.hp*100<h.max*v("grace",[60]) if R("grace") else R("lay") and not breaks[1] and h.hp*100<h.max*50:
            breaks[1]=1; heal(h.max*(v("lay",[12,16,20])+v("mercy",[4,6]))//100)
        if e.pchance and not poisoned and pct(e.pchance): poisoned=True
        if e.bchance and not bleeding and pct(e.bchance): bleeding=True
        check_vanish()
        if G("Thorns") and e.hp>0: damage(e,max(1,e.atk*G("Thorns")//100),False)
        if e.hp>0 and pct(G("Counter",40)): attack(.5,False,False,e)
    def enemy_turn(e):
        if e.hp<=0 or h.hp<=0: return
        if e.frozen>0:
            e.frozen-=1
            if not e.frozen: lost(e)
            return
        if e.silenced: e.silenced=False; e.blind=False; lost(e); return
        if e.immune>0: e.immune-=1
        e.braced=False; blind=e.blind; e.blind=False
        for _ in range(e.hits):
            if e.hp>0 and h.hp>0: enemy_hit(e,blind)
    def dot(e,amt):
        amt*=1+G("DotDamage")/100
        if G("DotCrit") and pct(crit_chance(e)): amt*=crit_power(e)
        damage(e,max(1,int(round(amt))),False)
    check_vanish()
    if R("barrier"): add_shield((v("barrier",[10,14,18])+v("sanctuary",[3,5]))/100)
    while h.hp>0 and alive() and rnd<60:
        rnd+=1
        if R("arcane_mastery"): gain(1)
        if poisoned: h.hp=max(0,h.hp-max(1,int(round(h.max*.03))))
        if bleeding and h.hp>0: h.hp=max(0,h.hp-max(1,int(round(h.max*.05))))
        if h.hp<=0: break
        if R("consec") and shield>0:
            foes=alive()
            total=(h.atk*v("consec",[40,55,70])/100+1.5*h.df)*(1+v("hallowed",[25,40])/100)
            for x in foes: damage(x,max(1,int(total/len(foes))),False,True)
            if R("renewal"): heal(h.max*len(foes)//100)
            if not alive(): break
        living=alive(); first=(ambush or night) and rnd==1
        for e in living:
            if first or e.speed>h.spd: enemy_turn(e)
        if h.hp<=0: break
        power=v("afterimage",[1.2,1.4]) if mirror else 1.0; mirror=False
        attack(power,True,True)
        def second():
            if h.hp>0 and alive() and pct(G("SecondStrike",100)): attack(.5,False,True); return True
            return False
        def extras(can):
            c=G("ExtraAttack"); n=(2 if pct(c-100) else 1) if c>100 else (1 if pct(c) else 0)
            for _ in range(n):
                if not alive(): break
                attack(1.0,False,True)
                if can: second()
        if second(): extras(False)
        extras(True)
        for e in living:
            if not first and e.speed<=h.spd: enemy_turn(e)
        if h.hp>0:
            for e in es:
                if e.hp>0 and e.bleeds:
                    amt=h.atk*(v("opportunity",K["bleed"]) or K["bleed"][0])*len(e.bleeds)
                    if e.pturns>0: amt*=1+v("hemorrhage",[.5,.75])
                    e.bleeds=[b-1 for b in e.bleeds if b>1]; dot(e,amt)
                if e.hp>0 and e.burn: e.burn-=1; dot(e,max(1,e.max_hp*5//100))
                if e.hp>0 and e.pturns>0:
                    dot(e,e.max_hp*v("poison",[.12,.14,.16,.18])*e.pstacks*K["poison_scale"]); e.pturns-=1
        if h.hp>0 and rnd<=10:
            for e in alive():
                if e.regen and e.hp<e.max_hp:
                    x=max(1,e.max_hp*e.regen//100)
                    if e.bleeds: x=int(x*(1-v("venom_edge",[.3])))
                    e.hp=min(e.max_hp,e.hp+x)
    if res_hp: h.max=base_max; h.hp=min(h.hp,h.max)
    if stats is not None: stats["rounds"]+=rnd; stats["fights"]+=1
    return h.hp>0 and not alive()

def generate_board_with_treasure(seed, lap):
    """Generate board with treasure corner spaces at SideLength*3 position."""
    board=f.generate_board(seed, lap)
    # Treasure space at SideLength*3 (per BoardGenerator.cs)
    treasure_pos=(len(board)//4)*3 if len(board)>=40 else 30
    if treasure_pos<len(board):
        board[treasure_pos]="Treasure"
    return board

def run(cls, seed, meta=None, s2=True, start=None, gear=None):
    rng=random.Random(seed); meta=meta or p.MetaStats()
    # Preserve smithing state across runs
    if gear and gear.smith:
        smith=gear.smith
    else:
        smith=Smithing()
    worn=[i for i in (gear.worn() if gear else []) if not (gear and gear.soul and i is gear.soul)]
    h=Hero(120+meta.hp_bonus(s2)+K["start_hp"], 18+meta.atk_bonus(s2)+K["start_atk"], 4+meta.def_bonus(s2), worn)
    sk={}
    learn(sk, start or rng.choice(offers(sk,cls,rng,"start")))
    soulrng=random.Random(seed^0x5151)
    shop=Shopper(cls,h,None,soulrng)
    shop.worn={i["slot"]:(i,0) for i in worn}
    if gear and gear.soul:
        it,st_=gear.soul_key; shop.soulid=it["id"]; shop.wear(it,st_,1); h.hp=h.max
    scaled=lambda x,l: int(x*(1+.10*(l-1)))
    lap=1; pos=0; ess=0; rolls=0; gold=50; idol=0
    loaded_dice_roll=None
    stats=dict(rounds=0,fights=0,shift=0); cause=None
    board=generate_board_with_treasure(seed,lap)
    E=lambda base,l: f.essence_reward(base,l,s2)*K["essence_mult"]
    def xp(n):
        h.xp+=n
        while h.xp>=20+10*(h.lvl-1):
            h.xp-=20+10*(h.lvl-1); h.lvl+=1
            h.max+=8; h.hp+=8; h.atk+=1; h.df+=1; h.spd+=1
            o=offers(sk,cls,rng)
            if o: learn(sk,rng.choice(o))
    def battle(es,ambush=False):
        nonlocal ess,gold,idol
        if idol:
            idol-=1
            for e in es: e.hp=e.max_hp=int(e.hp*1.15)
        n=len(es)
        if not fight(h,sk,es,lap,rng,ambush,stats): return False
        base_gold = rng.randint(15,30) if not ambush else rng.randint(15,30)*2
        gold += int(scaled(base_gold, lap) * (1.2 if f.is_night(lap) else 1))
        ess+=E(1,lap); xp(int(10*n*(1.33 if f.is_night(lap) else 1))); return True
    def smith_upgrade_attempt():
        """Try to upgrade smithing slots with available stones."""
        # Upgrade weakest slots first
        for slot in sorted(Smithing.SLOTS, key=lambda s: smith.levels[s]):
            if smith.stones>=smith.upgrade_cost(slot):
                smith.upgrade(slot)
    while h.hp>0 and rolls<1500:
        rolls+=1
        old=pos
        # Use loaded dice roll if available
        roll=loaded_dice_roll if loaded_dice_roll else f.roll_dice(rng)
        loaded_dice_roll=None
        pos+=roll
        if pos>=40:
            pos%=40
            if lap%7==0:
                if not fight(h,sk,boss(lap,rng,s2),lap,rng,False,stats): cause="boss"; break
                ess+=E(5,lap); xp(50); gold+=int(scaled(100,lap)*(1.2 if f.is_night(lap) else 1))
                o=offers(sk,cls,rng,"boss")
                if o: learn(sk,rng.choice(o))
            ess+=(max(f.lap_essence_reward(lap,s2),K["lap_floor"] if lap<=10 else 0)+K["lap_bonus"])*K["essence_mult"]
            up=offers(sk,cls,rng,"upgrade")
            if up and rng.random()<.5: learn(sk,rng.choice(up))
            else:
                c=rng.randrange(3)
                if c==0: h.max+=25; h.hp+=25
                elif c==1: h.atk+=4
                else: h.df+=2
            # Try smithing upgrades each lap
            smith_upgrade_attempt()
            lap+=1; board=generate_board_with_treasure(seed,lap)
        if K["shop"] and old<20<=old+(pos-old)%40: gold=shop.visit(gold,lap,pos==20)
        sp=board[pos]
        if sp=="Battle":
            if not battle(pack(lap,rng,s2)): cause="battle"; break
        elif sp=="Boost":
            c=rng.randrange(3)
            if c==0: h.max+=15; h.hp+=15
            elif c==1: h.atk+=3
            else: h.df+=1
        elif sp=="Rest": h.hp=min(h.max,h.hp+int(h.max*.3))
        elif sp=="Treasure":
            # Treasure corner: ScaledGold(40, lap) per RunRules.cs line 484
            gold+=scaled(40, lap)
        elif sp=="Chance":
            ev=roll_chance_event(lap, rng, f.is_night(lap))
            night=f.is_night(lap)
            if ev=="Healer":
                h.hp=min(h.max,h.hp+int(h.max*rng.uniform(.10,.25)))
            elif ev=="Trap":
                h.hp-=min(int(h.max*rng.uniform(.05,.15)),h.hp//2)
            elif ev=="TrainingDummy":
                xp(15+5*lap)
            elif ev=="EssenceCache":
                ess+=E(3,lap)
            elif ev=="Ambush":
                if not battle(pack(lap,rng,s2),True): cause="ambush"; break
            elif ev=="Purse":
                gold+=scaled(rng.randint(20,50),lap)
            elif ev=="Pickpocket":
                gold=max(0,gold-20)
            elif ev=="GroundShift":
                ch=0
                for k in range(pos+1,40):
                    if board[k] in("Battle","Chance") and ch<3: board[k]="Boost"; ch+=1
                stats["shift"]+=1
            elif ev=="LoadedDice":
                loaded_dice_roll=rng.randint(2,6)
            elif ev=="BloodAltar" and h.hp>.7*h.max:
                h.hp-=h.max//4; h.atk=int(round(h.atk*1.1))
            elif ev=="Gambler":
                if gold>=30:
                    gold-=30
                    if rng.random()<.5: gold+=scaled(rng.randint(50,120),lap)
            elif ev=="CursedIdol" and rng.random()<.5:
                idol=3; gold+=scaled(100,lap)
            elif ev=="BlackMarket":
                # Black Market: 3 Rare+ items at 30-80% markup, no potions
                # Bot: buy best affordable item
                best_item=None; best_score=0; best_cost=999
                for _ in range(3):
                    rar=better_rarity(lap,rng)
                    it=rng.choice([i for i in ITEMS.values() if i["rar"]==rar])
                    markup=1+rng.uniform(.3,.8)
                    cost=int(PRICE[rar]*markup)
                    sc=score(it)
                    if sc>best_score and cost<=gold:
                        best_item=it; best_score=sc; best_cost=cost
                if best_item:
                    gold-=best_cost
                    shop.loot.append((best_item,0))
            elif ev=="Bounty":
                # Bounty: fight elite enemy for Rare+ item + essence + XP
                elite=elite_enemy(lap,rng,s2)
                if fight(h,sk,[elite],lap,rng,False,stats):
                    # Reward: Rare+ item + essence + XP
                    rar=better_rarity(lap,rng)
                    it=rng.choice([i for i in ITEMS.values() if i["rar"]==rar])
                    shop.loot.append((it,0))
                    ess+=E(2,lap); xp(25+5*lap)
                else:
                    cause="bounty"; break
    # End-of-run: attempt more smithing upgrades and record smithing stats
    smith_upgrade_attempt()
    return dict(lap=lap, ess=int(round(ess)), rolls=rolls, rounds=stats["rounds"],
                fights=stats["fights"], cause=cause, lvl=h.lvl,
                loot=shop.loot, bought=len(shop.loot), gold=gold,
                smith_stones=smith.stones, smith_levels=dict(smith.levels))

def first_runs(cls, n, s2, start=None, seed=42):
    return [run(cls,seed+i,None,s2,start) for i in range(n)]

def progression(cls, sims, runs, s2, strategy="greedy", spend="stats", soul=False):
    """spend: stats | pulls (gear first) | one (one pull per run, rest stats)"""
    out=[[] for _ in range(runs)]
    for s in range(sims):
        meta=p.MetaStats(); rng=random.Random(s); gear=Gear(cls); grng=random.Random(7000+s)
        for n in range(runs):
            r=run(cls,100000+s*1000+n,meta,s2,gear=gear)
            meta.essence+=r["ess"]
            if spend!="stats":
                k=0
                while meta.essence>=K["pull_cost"] and (spend=="pulls" or k<1): meta.essence-=K["pull_cost"]; gear.pull(grng); k+=1
            if spend!="pulls": p.SPEND_STRATEGIES[strategy](meta,rng,s2)
            # Handle loot: decide what to keep vs breakdown for smithing
            loot=r.pop("loot")
            if soul and loot:
                kept,broken=gear.decide_loot(loot)
                r["breakdown"]=len(broken)
            r["pulls"]=gear.pulls
            r["smith_total_levels"]=sum(gear.smith.levels.values())
            r["smith_stones"]=gear.smith.stones
            out[n].append(r)
    return out

def summary(rs):
    laps=sorted(r["lap"] for r in rs); n=len(laps)
    return dict(avg=sum(laps)/n, p10=laps[n//10], med=laps[n//2], p90=laps[9*n//10],
                boss1=100*sum(l>7 for l in laps)/n, early=100*sum(l<=3 for l in laps)/n)

if __name__=="__main__":
    ap=argparse.ArgumentParser(); ap.add_argument("--current",action="store_true")
    ap.add_argument("--progress",action="store_true"); ap.add_argument("--proposed",action="store_true")
    ap.add_argument("--runs",type=int,default=1500)
    ap.add_argument("--gold",type=int,default=8,help="gold per enemy killed (a guess)")
    ap.add_argument("--no-shop",action="store_true")
    a=ap.parse_args(); s2=not a.current
    K.update(gold=a.gold, shop=not a.no_shop)
    if a.proposed: K.update(trio_lap=6, ogre_lap=6)
    for c in POOL:
        if a.progress:
            res=progression(c,100,25,s2,spend="one",soul=True)
            print(c)
            for i in (1,2,3,5,8,10,15,20,25):
                s=summary(res[i-1])
                avg_smith=st.mean(r.get("smith_total_levels",0) for r in res[i-1]) if "smith_total_levels" in res[i-1][0] else 0
                avg_essence=st.mean(r["ess"] for r in res[i-1])
                print(f"  run {i:>2}: avg lap {s['avg']:.1f} (p10 {s['p10']}, p90 {s['p90']}), past boss 1 {s['boss1']:.0f}%, essence {avg_essence:.0f}, smith lvl {avg_smith:.1f}")
        else:
            rs=first_runs(c,a.runs,s2); s=summary(rs)
            print(c, {k:round(v,1) for k,v in s.items()}, "ess",round(st.mean(r["ess"] for r in rs)),
                  "rolls",round(st.mean(r["rolls"] for r in rs)),"fights",round(st.mean(r["fights"] for r in rs)),
                  "deaths", {k:sum(r["cause"]==k for r in rs) for k in ("battle","ambush","boss","bounty")})
            for b in BASES[c]:
                if POOL[c][b][1]: continue
                s=summary(first_runs(c,a.runs,s2,b)); print(f"    start {b:<12} avg {s['avg']:.2f}  p10 {s['p10']} p90 {s['p90']}  died<=lap3 {s['early']:.0f}%")
