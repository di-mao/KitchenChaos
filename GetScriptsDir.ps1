function Show-Tree {
    param($Path, $Indent = "")
    Get-ChildItem -LiteralPath $Path | Where-Object { $_.Extension -ne ".meta" } | ForEach-Object {
        if ($_.PSIsContainer) {
            "$Indent├── $($_.Name)/"
            Show-Tree -Path $_.FullName -Indent "$Indent│   "
        } else {
            "$Indent├── $($_.Name)"
        }
    }
}

Show-Tree -Path "Assets\Scripts" | Out-File -Encoding utf8 scripts_tree.txt