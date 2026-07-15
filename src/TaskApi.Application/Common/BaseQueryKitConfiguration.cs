using QueryKit.Configuration;
using System;

namespace TaskApi.Application.Common;

public class BaseQueryKitConfiguration(Action<QueryKitSettings>? configureSettings) : QueryKitConfiguration(settings =>
{
    settings.AllowUnknownProperties = true;
    configureSettings?.Invoke(settings);
});