Describe 'WARP reference infrastructure' {
	BeforeAll {
		$skillDirectory = Split-Path -Parent $PSScriptRoot
		$validator = Join-Path $skillDirectory 'scripts\Test-WarpRefdInfra.ps1'
		$templateDirectory = Join-Path $skillDirectory 'assets\templates\src\__APP__'

		function Write-FixtureFile([string] $Path, [string] $Content) {
			[void][IO.Directory]::CreateDirectory((Split-Path -Parent $Path))
			[IO.File]::WriteAllText($Path, $Content)
		}

		function Assert-Equal($Actual, $Expected, [string] $Context) {
			if ($Actual -ne $Expected) { throw "$Context (expected '$Expected'; actual '$Actual')." }
		}

		function Assert-Matches([string] $Actual, [string] $Pattern) {
			if ($Actual -notmatch $Pattern) { throw "Expected output matching '$Pattern'; got: $Actual" }
		}

		$fixtureBase = Join-Path (Get-PSDrive TestDrive).Root 'work'
		$repository = Join-Path $fixtureBase 'Example'
		$appDirectory = Join-Path $repository 'src\App'
		$clone = Join-Path $fixtureBase 'git-refs\Example\WARP'
		$appProject = Join-Path $appDirectory 'Example.csproj'
		$devSolution = Join-Path $appDirectory 'Example.Dev.slnx'
		$warpProject = Join-Path $clone 'src\WarpToolkit.Outer\WarpToolkit.Outer.csproj'
		$analyzerProject = Join-Path $clone 'src\WarpToolkit.Analyzer\WarpToolkit.Analyzer.csproj'
		$assetsPath = Join-Path $appDirectory 'obj\source\project.assets.json'
		$warpAssetsPath = Join-Path (Split-Path -Parent $warpProject) 'obj\project.assets.json'

		foreach ($name in @('Directory.Build.props', 'Directory.Build.targets')) {
			$text = (Get-Content -LiteralPath (Join-Path $templateDirectory $name) -Raw).Replace('__REPO__', 'Example').Replace('__APP__', 'Example')
			Write-FixtureFile (Join-Path $appDirectory $name) $text
		}
		$targetsPath = Join-Path $appDirectory 'Directory.Build.targets'
		$targetsContent = Get-Content -LiteralPath $targetsPath -Raw
		Write-FixtureFile (Join-Path $repository 'eng\build.settings.psd1') @'
@{
	SourceSolution = 'src\App\Example.Dev.slnx'
	PackageSolution = 'src\App\Example.slnx'
	AppProject = 'src\App\Example.csproj'
}
'@
		Write-FixtureFile (Join-Path $appDirectory 'Example.slnx') '<Solution><Project Path="Example.csproj" /></Solution>'
		Write-FixtureFile $analyzerProject @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net11.0</TargetFramework></PropertyGroup>
</Project>
'@
		$solutionContent = @'
<Solution>
  <Project Path="Example.csproj" />
  <Project Path="..\..\..\git-refs\Example\WARP\src\WarpToolkit.Outer\WarpToolkit.Outer.csproj" />
  <Project Path="..\..\..\git-refs\Example\WARP\src\WarpToolkit.Analyzer\WarpToolkit.Analyzer.csproj" />
</Solution>
'@
		$appContent = @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net11.0</TargetFramework></PropertyGroup>
  <ItemGroup>
	<WarpSourceProject Include="$(WarpSourceRoot)src\WarpToolkit.Outer\WarpToolkit.Outer.csproj" />
	<PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
  </ItemGroup>
  <ItemGroup Condition="'$(UsePackageDependency)' == 'false'">
	<ProjectReference Include="@(WarpSourceProject)" />
  </ItemGroup>
  <ItemGroup Condition="'$(UsePackageDependency)' == 'true'">
	<PackageReference Include="WarpToolkit.Outer" Version="1.0.0" />
  </ItemGroup>
</Project>
'@
		$warpContent = @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFrameworks>net10.0;net11.0</TargetFrameworks></PropertyGroup>
  <ItemGroup Condition="'$(TargetFramework)' == 'net11.0'">
	<ProjectReference Include="..\WarpToolkit.Analyzer\WarpToolkit.Analyzer.csproj" ReferenceOutputAssembly="false" />
  </ItemGroup>
</Project>
'@
	}

	BeforeEach {
		Write-FixtureFile $devSolution $solutionContent
		Write-FixtureFile $appProject $appContent
		Write-FixtureFile $warpProject $warpContent
		Write-FixtureFile $targetsPath $targetsContent
		foreach ($path in @($assetsPath, $warpAssetsPath)) {
			if (Test-Path -LiteralPath $path) { Remove-Item -LiteralPath $path }
		}
	}

	It 'accepts a complete source graph with unrelated third-party packages' {
		$output = & pwsh -NoProfile -File $validator -RepositoryRoot $repository -Json
		$findings = $output | ConvertFrom-Json
		Assert-Equal @($findings | Where-Object { $_.Rule -eq 'dev-graph' -and $_.Status -eq 'PASS' }).Count 1 'Complete source graph'
		Assert-Equal @($findings | Where-Object { $_.Rule -eq 'reference-guard' -and $_.Status -eq 'PASS' }).Count 1 'Reference guard'
		Assert-Equal @($findings | Where-Object { $_.Rule -eq 'dev-assets' -and $_.Status -eq 'WARN' }).Count 1 'Missing restore assets warning'
	}

	It 'reports missing conditional project references, unlinked sources and WARP packages' {
		$analyzerEntry = '  <Project Path="..\..\..\git-refs\Example\WARP\src\WarpToolkit.Analyzer\WarpToolkit.Analyzer.csproj" />'
		$missingEntry = '<Project Path="..\..\..\git-refs\Example\WARP\src\WarpToolkit.Missing\WarpToolkit.Missing.csproj" /></Solution>'
		Write-FixtureFile $devSolution ($solutionContent.Replace($analyzerEntry, '').Replace('</Solution>', $missingEntry))
		Write-FixtureFile $targetsPath ($targetsContent.Replace('CollectPackageReferences;PrepareForBuild', 'PrepareForBuild'))
		Write-FixtureFile $appProject ($appContent.Replace('<ProjectReference Include="@(WarpSourceProject)" />', '<ProjectReference Include="@(WarpSourceProject)" Condition="false" />'))
		$packageGroup = @'
  <ItemGroup Condition="'$(TargetFramework)' == 'net11.0' and '$(Configuration)' == 'Release'">
	<PackageReference Include="WarpToolkit.Leak" Version="1.0.0" />
  </ItemGroup>
</Project>
'@
		Write-FixtureFile $warpProject ($warpContent.Replace('</Project>', $packageGroup))
		Write-FixtureFile $assetsPath '{"libraries":{"WarpToolkit.Transitive/1.0.0":{"type":"package"}}}'
		Write-FixtureFile $warpAssetsPath '{"libraries":{"WarpToolkit.CloneTransitive/1.0.0":{"type":"package"}}}'

		$output = & pwsh -NoProfile -File $validator -RepositoryRoot $repository -Json
		$findings = $output | ConvertFrom-Json
		$errors = @($findings | Where-Object { $_.Rule -eq 'dev-graph' -and $_.Status -eq 'FAIL' }).Message -join "`n"
		Assert-Matches $errors 'Project references absent.*WarpToolkit.Analyzer'
		Assert-Matches $errors 'WarpSourceProject items not linked'
		Assert-Matches $errors 'WARP PackageReferences.*WarpToolkit.Leak'
		Assert-Equal @($findings | Where-Object { $_.Rule -eq 'dev-solution' -and $_.Status -eq 'FAIL' -and $_.Message -match 'WarpToolkit.Missing' }).Count 1 'Missing listed project'
		Assert-Equal @($findings | Where-Object { $_.Rule -eq 'reference-guard' -and $_.Status -eq 'FAIL' }).Count 1 'Missing restore guard'
		$assetsErrors = @($findings | Where-Object { $_.Rule -eq 'dev-assets' -and $_.Status -eq 'FAIL' }).Message -join "`n"
		Assert-Matches $assetsErrors 'WarpToolkit.Transitive'
		Assert-Matches $assetsErrors 'WarpToolkit.CloneTransitive'
	}

	It 'rejects Dev/package overrides and accidental source packages while allowing package mode' {
		$mode = & dotnet msbuild $appProject -nologo -nodeReuse:false -tl:on -p:SolutionName=Example.dev -getProperty:UsePackageDependency
		Assert-Equal $LASTEXITCODE 0 'Dev mode evaluation'
		Assert-Equal ($mode -join '').Trim() 'false' 'Lowercase Dev solution mode'

		$output = & dotnet restore $devSolution --tl:on -nodeReuse:false -p:UsePackageDependency=true 2>&1
		if ($LASTEXITCODE -eq 0) { throw 'Dev solution unexpectedly allowed package mode.' }
		Assert-Matches ($output -join "`n") 'requires WARP project references'
		$output = & dotnet build $appProject --no-restore --tl:on -nodeReuse:false -p:SolutionName=Example.Dev -p:UsePackageDependency=true 2>&1
		if ($LASTEXITCODE -eq 0) { throw 'Dev build unexpectedly allowed package mode.' }
		Assert-Matches ($output -join "`n") 'requires WARP project references'

		$leak = '<ItemGroup><PackageReference Include="warptoolkit.Leak" Version="1.0.0" /></ItemGroup></Project>'
		Write-FixtureFile $appProject ($appContent.Replace('</Project>', $leak))
		$output = & dotnet restore $devSolution --tl:on -nodeReuse:false 2>&1
		if ($LASTEXITCODE -eq 0) { throw 'Source mode unexpectedly allowed a WARP package.' }
		Assert-Matches ($output -join "`n") 'Source mode cannot reference WARP NuGet packages'

		$missingSource = $appContent.Replace('WarpToolkit.Outer\WarpToolkit.Outer.csproj', 'WarpToolkit.Missing\WarpToolkit.Missing.csproj')
		Write-FixtureFile $appProject $missingSource
		$output = & dotnet restore $devSolution --tl:on -nodeReuse:false 2>&1
		if ($LASTEXITCODE -eq 0) { throw 'Source mode unexpectedly allowed a missing WARP project.' }
		Assert-Matches ($output -join "`n") 'Source mode requires .*WarpToolkit.Missing'

		Write-FixtureFile $appProject $appContent
		$output = & dotnet msbuild $appProject -nologo -nodeReuse:false -tl:on -p:SolutionName=Example -t:ValidateWarpReferenceMode 2>&1
		Assert-Equal $LASTEXITCODE 0 'Normal package mode'
	}
}
