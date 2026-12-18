.PHONY: install setup run-dist run lint lint-fix

install:
	dotnet tool restore
	dotnet restore src/App

setup: install
	dotnet publish src/App -c Release -o dist

ifeq ($(firstword $(MAKECMDGOALS)),run-dist)
run-dist: ARGS ?= $(wordlist 2,$(words $(MAKECMDGOALS)),$(MAKECMDGOALS))
ifneq ($(word 2,$(MAKECMDGOALS)),)
MAKEFLAGS += -s
endif
endif

run-dist:
	./dist/App $(ARGS)

run:
	dotnet run --project src/App -- $(ARGS)

lint:
	dotnet csharpier check .

lint-fix:
	dotnet csharpier format .

build:
	dotnet build

test:
	dotnet test tests/App.Tests
