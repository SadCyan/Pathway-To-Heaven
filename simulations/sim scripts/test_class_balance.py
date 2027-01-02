"""
Test script to verify all 6 classes work in the simulation.

Run: python3 test_class_balance.py
"""

import sys
import os
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), "."))

from first_run_sim import (
    simulate_run, run_simulations,
    ClassId, BASE_HP, BASE_ATK, BASE_DEF, BASE_SPEED
)


def test_single_class(class_id: str, seed: int = 42):
    """Test a single class with one run."""
    print(f"\n{'='*60}")
    print(f"Testing {class_id.upper()}")
    print(f"{'='*60}")
    
    result = simulate_run(class_id, seed, max_turns=1000)
    lap, essence, level, battles = result[:4]
    log = result[4] if len(result) > 4 else []
    
    print(f"Laps reached: {lap}")
    print(f"Essence earned: {essence}")
    print(f"Max level: {level}")
    print(f"Battles won: {battles}")
    
    # Show last few log entries
    print(f"\nLast events:")
    for entry in log[-10:]:
        print(f"  {entry}")
    
    return lap, essence, level, battles


def test_all_classes_one_run():
    """Test all classes with one run each."""
    print("\n" + "="*60)
    print("ALL CLASSES - ONE RUN EACH")
    print("="*60)
    
    classes = ["shadowblade", "spellweaver", "paladin", 
               "blade_charmer", "duelist", "summoner"]
    
    print(f"\n{'Class':<16} {'Laps':>6} {'Essence':>8} {'Level':>6} {'Battles':>8}")
    print("-"*60)
    
    for class_id in classes:
        result = test_single_class(class_id)
        lap, essence, level, battles = result[:4]
        print(f"{class_id:<16} {lap:>6} {essence:>8} {level:>6} {battles:>8}")


def test_all_classes_multiple_runs():
    """Test all classes with multiple runs to get statistics."""
    print("\n" + "="*60)
    print("ALL CLASSES - MULTIPLE RUNS (100 runs each)")
    print("="*60)
    
    classes = ["shadowblade", "spellweaver", "paladin", 
               "blade_charmer", "duelist", "summoner"]
    
    print(f"\n{'Class':<16} {'Avg Lap':>8} {'Median':>8} {'Min':>5} {'Max':>5}")
    print("-"*60)
    
    for class_id in classes:
        results = run_simulations(class_id, num_runs=100, base_seed=42, stage2=False)
        print(f"{class_id:<16} {results['avg_laps']:>8.2f} {results['median_laps']:>8.2f} {results['min_laps']:>5} {results['max_laps']:>5}")


def test_stage2_scaling():
    """Test all classes with Stage-2 scaling."""
    print("\n" + "="*60)
    print("ALL CLASSES - STAGE-2 SCALING (100 runs each)")
    print("="*60)
    
    classes = ["shadowblade", "spellweaver", "paladin", 
               "blade_charmer", "duelist", "summoner"]
    
    print(f"\n{'Class':<16} {'Avg Lap':>8} {'Median':>8} {'Min':>5} {'Max':>5}")
    print("-"*60)
    
    for class_id in classes:
        results = run_simulations(class_id, num_runs=100, base_seed=42, stage2=True)
        print(f"{class_id:<16} {results['avg_laps']:>8.2f} {results['median_laps']:>8.2f} {results['min_laps']:>5} {results['max_laps']:>5}")


def test_balance_comparison():
    """Compare balance across all classes."""
    print("\n" + "="*60)
    print("BALANCE COMPARISON (100 runs each, Stage-2)")
    print("="*60)
    
    classes = ["shadowblade", "spellweaver", "paladin", 
               "blade_charmer", "duelist", "summoner"]
    
    results = {}
    for class_id in classes:
        results[class_id] = run_simulations(class_id, num_runs=100, base_seed=42, stage2=True)
    
    print(f"\n{'Class':<16} {'Avg':>6} {'Med':>5} {'P10':>4} {'P90':>5} {'Range':>6}")
    print("-"*60)
    
    for class_id in classes:
        r = results[class_id]
        range_val = r['max_laps'] - r['min_laps']
        print(f"{class_id:<16} {r['avg_laps']:>6.2f} {r['median_laps']:>5.2f} {r['p10_laps']:>4.2f} {r['p90_laps']:>5.2f} {range_val:>6}")


if __name__ == "__main__":
    import argparse
    
    parser = argparse.ArgumentParser(description="Test all 6 classes")
    parser.add_argument("--single", action="store_true", help="Test one run per class")
    parser.add_argument("--multi", action="store_true", help="Test 100 runs per class")
    parser.add_argument("--stage2", action="store_true", help="Use Stage-2 scaling")
    parser.add_argument("--balance", action="store_true", help="Show balance comparison")
    
    args = parser.parse_args()
    
    if args.single:
        test_all_classes_one_run()
    elif args.multi:
        test_all_classes_multiple_runs()
        if args.stage2:
            test_stage2_scaling()
    elif args.balance:
        test_balance_comparison()
    else:
        print("Usage: python3 test_class_balance.py [OPTIONS]")
        print("  --single     Test one run per class")
        print("  --multi      Test 100 runs per class")
        print("  --stage2     Use Stage-2 scaling")
        print("  --balance    Show balance comparison")
        print("\nRunning all tests...")
        
        test_all_classes_one_run()
        test_all_classes_multiple_runs()
        test_balance_comparison()