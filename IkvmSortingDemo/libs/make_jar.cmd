@echo off

:: openjdk version "1.8.0_312"
set JAVAPATH=C:\Program Files\Java\jdk8u312-full\bin\
set JAVAOPTS=-J-Dfile.encoding=UTF-8

"%JAVAPATH%\javac" %JAVAOPTS% Sorter.java 2> errors.log

IF %ERRORLEVEL% == 0 (
    echo == Java class compiled OK ==
	jar cf sorter.jar Sorter.class
) ELSE (
	echo == ERROR Java compilation ==
	type errors.log
)

