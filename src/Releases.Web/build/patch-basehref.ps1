param([string]$IndexHtmlPath)

$content = [IO.File]::ReadAllText($IndexHtmlPath)
$content = $content.Replace('<base href="/" />', '<base href="/Releases/" />')
[IO.File]::WriteAllText($IndexHtmlPath, $content)

Write-Host "Patched base href in $IndexHtmlPath"
