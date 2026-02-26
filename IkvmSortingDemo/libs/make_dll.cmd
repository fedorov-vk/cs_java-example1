@echo off

set IKVMC_PATH=%USERPROFILE%\.nuget\packages\ikvm.msbuild.tools.runtime.win-x64\8.15.0\ikvmc\net472\win-x64
set LIB_PATH=C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.7.2
set IKVM_RUNTIME_PATH=%USERPROFILE%\.nuget\packages\ikvm\8.15.0\lib\net472

%IKVMC_PATH%\ikvmc.exe -target:library -out:"..\bin\x64\sorter.dll" "sorter.jar" ^
 -lib:"%LIB_PATH%" ^
 -runtime:"%IKVM_RUNTIME_PATH%\IKVM.Runtime.dll"

set IKVMC_PATH=
set LIB_PATH=
set IKVM_RUNTIME_PATH=
