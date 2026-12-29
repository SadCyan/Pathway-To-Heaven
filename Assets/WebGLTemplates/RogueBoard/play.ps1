# Tiny local web server for the Path to Heaven WebGL playtest build.
# Uses only Windows' built-in PowerShell; nothing to install.
# Double-click "Start Game.bat" to run it.

$ErrorActionPreference = "Stop"

$root = $PSScriptRoot
if (-not $root) { $root = Split-Path -Parent $MyInvocation.MyCommand.Path }
$root = [System.IO.Path]::GetFullPath($root)
$rootPrefix = $root.TrimEnd('\') + '\'

function Send-Response {
    param(
        [System.IO.Stream]$Stream,
        [int]$Status,
        [string]$Reason,
        [string]$ContentType,
        [byte[]]$Body,
        [string]$Method
    )

    $length = 0
    if ($Body) { $length = $Body.Length }

    $head = "HTTP/1.1 $Status $Reason`r`n" +
            "Content-Type: $ContentType`r`n" +
            "Content-Length: $length`r`n" +
            "Cache-Control: no-cache`r`n" +
            "Connection: close`r`n`r`n"
    $headBytes = [System.Text.Encoding]::ASCII.GetBytes($head)
    $Stream.Write($headBytes, 0, $headBytes.Length)

    if ($Body -and $Method -ne "HEAD") {
        $Stream.Write($Body, 0, $Body.Length)
    }
    $Stream.Flush()
}

# Find a free port, preferring 8000 to keep the browser save data consistent.
$listener = $null
$port = 0
for ($candidate = 8000; $candidate -lt 8020; $candidate++) {
    $tryListener = $null
    try {
        $tryListener = [System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Loopback, $candidate)
        $tryListener.Start()
        $listener = $tryListener
        $port = $candidate
        break
    } catch {
        if ($tryListener) {
            try { $tryListener.Stop() } catch { }
        }
    }
}

if (-not $listener) {
    Write-Host ""
    Write-Host "Could not find a free local port (8000-8019)." -ForegroundColor Red
    Write-Host "Close any other copies of the game server and try again."
    exit 1
}

$url = "http://localhost:$port/"
Write-Host ""
Write-Host "  Path to Heaven - local playtest server" -ForegroundColor Cyan
Write-Host "  --------------------------------------"
Write-Host "  A browser tab should open by itself. If it does not, open:"
Write-Host "  $url"
Write-Host ""
Write-Host "  Keep this window open while playing." -ForegroundColor Green
Write-Host "  Close this window to stop the server."
Write-Host ""

try {
    Start-Process $url
} catch {
    # The address is printed above if the browser cannot be opened automatically.
}

try {
    while ($true) {
        $client = $listener.AcceptTcpClient()
        try {
            $client.ReceiveTimeout = 3000
            $client.SendTimeout = 60000
            $stream = $client.GetStream()
            $reader = [System.IO.StreamReader]::new($stream, [System.Text.Encoding]::ASCII, $false, 4096, $true)

            $requestLine = $reader.ReadLine()
            if ([string]::IsNullOrWhiteSpace($requestLine)) { continue }

            # Drain the request headers (we only handle GET/HEAD, which have no body).
            while ($true) {
                $line = $reader.ReadLine()
                if ($null -eq $line -or $line.Length -eq 0) { break }
            }

            $parts = $requestLine.Split(' ')
            if ($parts.Length -lt 2) {
                Send-Response $stream 400 "Bad Request" "text/plain; charset=utf-8" ([System.Text.Encoding]::UTF8.GetBytes("Bad request")) "GET"
                continue
            }

            $method = $parts[0].ToUpperInvariant()
            $rawTarget = $parts[1]

            if ($method -eq "OPTIONS") {
                Send-Response $stream 204 "No Content" "text/plain" $null $method
                continue
            }
            if ($method -ne "GET" -and $method -ne "HEAD") {
                Send-Response $stream 405 "Method Not Allowed" "text/plain; charset=utf-8" ([System.Text.Encoding]::UTF8.GetBytes("Method not allowed")) $method
                continue
            }

            $target = $rawTarget.Split('?')[0].Split('#')[0]
            $target = [System.Uri]::UnescapeDataString($target)
            if ($target.StartsWith("/")) { $target = $target.Substring(1) }
            $relative = $target.Replace('/', '\')

            if ($relative.Length -eq 0 -or $relative.EndsWith('\')) {
                $relative = $relative + "index.html"
            }

            $fullPath = [System.IO.Path]::GetFullPath([System.IO.Path]::Combine($root, $relative))

            if (-not $fullPath.StartsWith($rootPrefix, [System.StringComparison]::OrdinalIgnoreCase)) {
                Send-Response $stream 403 "Forbidden" "text/plain; charset=utf-8" ([System.Text.Encoding]::UTF8.GetBytes("Forbidden")) $method
                continue
            }

            if (-not [System.IO.File]::Exists($fullPath)) {
                Send-Response $stream 404 "Not Found" "text/plain; charset=utf-8" ([System.Text.Encoding]::UTF8.GetBytes("Not found")) $method
                continue
            }

            $ext = [System.IO.Path]::GetExtension($fullPath).ToLowerInvariant()
            $mime = "application/octet-stream"
            switch ($ext) {
                ".html" { $mime = "text/html; charset=utf-8" }
                ".htm"  { $mime = "text/html; charset=utf-8" }
                ".js"   { $mime = "application/javascript; charset=utf-8" }
                ".wasm" { $mime = "application/wasm" }
                ".json" { $mime = "application/json; charset=utf-8" }
                ".css"  { $mime = "text/css; charset=utf-8" }
                ".txt"  { $mime = "text/plain; charset=utf-8" }
                ".png"  { $mime = "image/png" }
                ".jpg"  { $mime = "image/jpeg" }
                ".svg"  { $mime = "image/svg+xml" }
                ".ico"  { $mime = "image/x-icon" }
            }

            $bytes = [System.IO.File]::ReadAllBytes($fullPath)
            Send-Response $stream 200 "OK" $mime $bytes $method
        } catch {
            # A browser may close a connection early; ignore and keep serving.
        } finally {
            if ($client) {
                try { $client.Close() } catch { }
            }
        }
    }
} finally {
    $listener.Stop()
}
