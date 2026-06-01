using CSnakes.Runtime;
using CSnakes.Runtime.PackageManagement;
using CSnakes.Runtime.Python;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

var builder = Host.CreateApplicationBuilder(args);
var home = Path.Join(Environment.CurrentDirectory, ".venv");

builder.Services
    .WithPython()
    .WithVirtualEnvironment(home)
    .WithPipInstaller()
    .FromRedistributable();  

var app = builder.Build();
var env = app.Services.GetRequiredService<IPythonEnvironment>();

var installer = app.Services.GetRequiredService<IPythonPackageInstaller>();
await installer.InstallPackages(["numpy==2.4.6", "pokemon==0.36"]);

var locals = new Dictionary<string, PyObject>();
var globals = new Dictionary<string, PyObject>();
 env.Execute(@"
import numpy as np
from pokemon.master import catch_em_all, get_pokemon
x = np.__version__
pid=25
pokemons = catch_em_all()
pokemon = get_pokemon(pid=pid, pokemons=pokemons)
avatar = pokemon[pid][""ascii""]", locals, globals);
Console.WriteLine($"Numpy version = {locals["x"]}");

Console.WriteLine($"{locals["avatar"]}");