# Script para execução dos testes automatizados.
# Executar testes unitários e de integração.
# Garantir que os testes rodem a partir da raiz do projeto.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Push-Location "$PSScriptRoot\.."
try {
    dotnet test tests/Application.UnitTests/Application.UnitTests.csproj
    dotnet test tests/Api.IntegrationTests/Api.IntegrationTests.csproj
}
finally {
    Pop-Location
}
