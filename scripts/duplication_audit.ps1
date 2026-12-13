$root = 'C:\Users\tigra\source\repos\TigoS\MultiMap'

function Audit-Duplication {
	param([string]$ScopeRoot, [string]$Label)

	$files = Get-ChildItem -LiteralPath $ScopeRoot -Recurse -File -Filter *.cs |
		Where-Object { $_.FullName -notmatch '\\(bin|obj|\.git)\\' } |
		Sort-Object FullName

	$normalizedByFile = @{}
	$total = 0

	foreach ($file in $files) {
		$text = [System.IO.File]::ReadAllText($file.FullName)
		$text = [regex]::Replace($text, '/\*.*?\*/', { param($m) "`n" * $m.Value.Split("`n").Count }, [Text.RegularExpressions.RegexOptions]::Singleline)
		$lines = @()
		foreach ($raw in $text -split "`r?`n") {
			$line = [regex]::Replace($raw, '//.*$', '')
			$line = [regex]::Replace($line, '"(?:\\.|[^"\\])*"', '"<STRING>"')
			$line = [regex]::Replace($line, "'(?:\\.|[^'\\])*'", "'<CHAR>'")
			$line = $line.Trim()
			if ($line) { $lines += $line }
		}
		$normalizedByFile[$file.FullName] = $lines
		$total += $lines.Count
	}

	Write-Host ("{0}: {1} C# files, {2} normalized nonblank lines" -f $Label, $files.Count, $total)

	foreach ($window in @(6, 8, 12)) {
		$positions = @{}
		foreach ($entry in $normalizedByFile.GetEnumerator()) {
			$lines = $entry.Value
			if ($lines.Count -lt $window) { continue }
			for ($i = 0; $i -le $lines.Count - $window; $i++) {
				$block = ($lines[$i..($i + $window - 1)] -join "`n")
				if (-not $positions.ContainsKey($block)) { $positions[$block] = @() }
				$positions[$block] += [pscustomobject]@{Path=$entry.Key; Start=$i}
			}
		}

		$repeatedCount = 0
		$covered = @{}
		$repeatedLocations = @{}
		foreach ($entry in $positions.GetEnumerator()) {
			$locs = @($entry.Value | Sort-Object Path,Start -Unique)
			if ($locs.Count -lt 2) { continue }
			$repeatedCount++
			foreach ($loc in $locs) {
				for ($j = 0; $j -lt $window; $j++) {
					$covered[("{0}|{1}" -f $loc.Path,$loc.Start + $j)] = $true
				}
			}
			$repeatedLocations[$entry.Key] = $locs
		}

		$coveredLines = $covered.Count
		$pct = if ($total -gt 0) { $coveredLines / $total * 100 } else { 0 }
		Write-Host ("  >= {0}-line exact normalized window: {1} repeated blocks, {2}/{3} normalized lines covered ({4:N2}% window coverage)" -f $window,$repeatedCount,$coveredLines,$total,$pct)

		$top = $repeatedLocations.GetEnumerator() | Sort-Object @{Expression={($_.Value | Measure-Object).Count};Descending=$true} | Select-Object -First 10
		foreach ($entry in $top) {
			$preview = (($entry.Key -split "`n" | Select-Object -First 3) -join ' ')
			if ($preview.Length -gt 100) { $preview = $preview.Substring(0,100) }
			$locCount = ($entry.Value | Measure-Object).Count
			Write-Host ("    {0} locations: {1}" -f $locCount,$preview)
		}
	}
}

Audit-Duplication (Join-Path $root 'MultiMap') 'MultiMap production library'
Audit-Duplication $root 'Repository C# sources'
