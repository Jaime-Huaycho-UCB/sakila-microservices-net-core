# Inicia todos los microservicios .NET en paralelo con salida coloreada.
# Uso (Windows PowerShell / pwsh):  .\start-all.ps1
# Para: Ctrl+C — mata todos los procesos y libera los puertos automáticamente.

$ErrorActionPreference = "Stop"
$BASE = Split-Path -Parent $MyInvocation.MyCommand.Path

$Services = @(
    @{ Dir = "ms-customer-rest";     Name = "ms-customer-rest    "; Color = "Green"   }
    @{ Dir = "ms-inventory-soap";    Name = "ms-inventory-soap   "; Color = "Yellow"  }
    @{ Dir = "ms-business-graphql";  Name = "ms-business-graphql "; Color = "Blue"    }
    @{ Dir = "ms-reports-websocket"; Name = "ms-reports-websocket"; Color = "Magenta" }
)

$Ports  = @(5010, 5002, 5003, 5004, 5001)
$Procs  = [System.Collections.Generic.List[System.Diagnostics.Process]]::new()

# ── Cleanup ───────────────────────────────────────────────────────────────────
function Stop-AllServices {
    Write-Host "`n[start-all] Deteniendo todos los servicios..." -ForegroundColor Cyan

    foreach ($proc in $Procs) {
        if (-not $proc.HasExited) {
            try { $proc.Kill($true) } catch { }   # $true = incluye procesos hijo
        }
    }

    # Matar por puerto lo que quede (fallback)
    foreach ($port in $Ports) {
        try {
            $conns = Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue
            foreach ($c in $conns) {
                Stop-Process -Id $c.OwningProcess -Force -ErrorAction SilentlyContinue
            }
        } catch { }
    }

    Write-Host "[start-all] Todos los servicios detenidos. Puertos liberados." -ForegroundColor Cyan
}

# ── Lanza un servicio y devuelve el Process object ────────────────────────────
function Start-Service {
    param([string]$Dir, [string]$Name, [string]$Color)

    $logOut = Join-Path $env:TEMP "sakila-${Dir}-out.log"
    $logErr = Join-Path $env:TEMP "sakila-${Dir}-err.log"
    "" | Set-Content $logOut
    "" | Set-Content $logErr

    $proc = Start-Process `
        -FilePath   "dotnet" `
        -ArgumentList "run" `
        -WorkingDirectory (Join-Path $BASE $Dir) `
        -RedirectStandardOutput $logOut `
        -RedirectStandardError  $logErr `
        -PassThru `
        -NoNewWindow

    # Job de tail: lee el log y lo imprime con prefijo coloreado
    $null = Start-Job -ScriptBlock {
        param($log, $name, $color)
        $pos = 0
        while ($true) {
            if (Test-Path $log) {
                $lines = Get-Content $log -ErrorAction SilentlyContinue
                if ($lines -and $lines.Count -gt $pos) {
                    $lines[$pos..($lines.Count - 1)] | ForEach-Object {
                        Write-Host "[${name}] $_" -ForegroundColor $color
                    }
                    $pos = $lines.Count
                }
            }
            Start-Sleep -Milliseconds 300
        }
    } -ArgumentList $logOut, $Name, $Color

    return $proc
}

# ── Arrancar microservicios ───────────────────────────────────────────────────
Write-Host "[start-all] Arrancando microservicios..." -ForegroundColor Cyan

foreach ($svc in $Services) {
    $proc = Start-Service -Dir $svc.Dir -Name $svc.Name -Color $svc.Color
    $Procs.Add($proc)
    Write-Host "[start-all] $($svc.Name) — PID $($proc.Id)" -ForegroundColor $svc.Color
}

Write-Host "[start-all] Esperando 5 s antes de arrancar el gateway..." -ForegroundColor Cyan
Start-Sleep -Seconds 5

$gateway = Start-Service -Dir "gateway-sakila" -Name "gateway-sakila      " -Color "Red"
$Procs.Add($gateway)
Write-Host "[start-all] gateway-sakila       — PID $($gateway.Id)" -ForegroundColor Red

Write-Host "[start-all] Todos los servicios iniciados. Presiona Ctrl+C para detenerlos." -ForegroundColor Cyan

# ── Esperar y recibir output de los jobs de tail ──────────────────────────────
try {
    while ($true) {
        Get-Job | Receive-Job -ErrorAction SilentlyContinue
        Start-Sleep -Milliseconds 200
    }
} finally {
    Stop-AllServices
    Get-Job | Stop-Job -PassThru | Remove-Job -Force
}
