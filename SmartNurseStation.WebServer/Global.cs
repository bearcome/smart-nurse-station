global using System.Text;
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Mvc;
global using MQTTnet;
global using MQTTnet.Server;
global using NLog;
global using Orleans;
global using SmartNurseStation.Common;
global using SmartNurseStation.DBModel;
global using SmartNurseStation.IGrains;
global using SmartNurseStation.IGrains.Base;
global using SmartNurseStation.IGrains.InfusionPump;
global using SmartNurseStation.ViewModel;
global using SmartNurseStation.ViewModel.BedModel;
global using SmartNurseStation.ViewModel.Common;
global using SmartNurseStation.WebServer.AppCode;
global using SmartNurseStation.WebServer.Services;
global using ILogger = NLog.ILogger;

