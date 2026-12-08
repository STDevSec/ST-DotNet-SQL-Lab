# Uso: ./scripts/package-student.ps1          paquete del curso (sin soluciones ni material del instructor)
#      ./scripts/package-student.ps1 exam     paquete de entrevista: solo el ejercicio 02, sin pistas
param([ValidateSet('course', 'exam')][string]$Kind = 'course')
$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
$out = "dist/st-dotnet-sql-lab-$Kind"
Remove-Item $out, "$out.zip" -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force "$out/exercises", "$out/docs", "$out/scripts" | Out-Null
Copy-Item db, frontend, docker-compose.yml, .env.example, .gitignore, .gitattributes, LICENSE $out -Recurse
foreach ($name in 'setup', 'run', 'reset') { Copy-Item "scripts/$name.sh", "scripts/$name.ps1" "$out/scripts" }
foreach ($dir in Get-ChildItem exercises -Directory) {
    if ($Kind -eq 'exam' -and $dir.Name -ne '02-inventory') { continue }
    $target = "$out/exercises/$($dir.Name)"
    New-Item -ItemType Directory $target | Out-Null
    Copy-Item "$($dir.FullName)/starter", "$($dir.FullName)/API-CONTRACT.md", "$($dir.FullName)/requests.http" $target -Recurse
    $text = [IO.File]::ReadAllText("$($dir.FullName)/README.md")
    if ($Kind -eq 'exam') { $text = ($text -split '(?m)^## Pistas')[0] }
    [IO.File]::WriteAllText((Join-Path (Resolve-Path $target) 'README.md'), $text)
    Remove-Item "$target/starter/bin", "$target/starter/obj" -Recurse -Force -ErrorAction SilentlyContinue
}
foreach ($name in 'setup-windows', 'setup-linux', 'troubleshooting', 'dotnet-cli') { Copy-Item "docs/$name.md" "$out/docs" }
Copy-Item docs/images, docs/database-clients "$out/docs" -Recurse
if ($Kind -eq 'course') {
    Copy-Item docs/dotnet-fundamentals.md, docs/sql-fundamentals.md "$out/docs"
    Copy-Item Starters.slnx, .vscode $out -Recurse
}
Copy-Item docs/student-readme.md "$out/README.md"
Compress-Archive $out "$out.zip"
Write-Host "Listo: $out.zip"
