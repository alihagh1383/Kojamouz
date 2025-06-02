get-childitem -r | where-object { $_.Name -match 'bin' } | rm -r -force
get-childitem -r | where-object { $_.Name -match 'obj' } | rm -r -force
get-childitem -r | where-object { $_.Name -match '.vs' } | rm -r -force
get-childitem -r | where-object { $_.Name -match '.idea' } | rm -r -force
