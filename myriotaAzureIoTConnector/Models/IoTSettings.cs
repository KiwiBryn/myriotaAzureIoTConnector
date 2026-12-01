// Copyright (c) August 2023, devMobile Software, MIT License
//
namespace devMobile.IoT.MyriotaAzureIoTConnector.Connector.Models;

public enum AzureIotHubConnectionType
{
   Undefined = 0,
   DeviceConnectionString,
   DeviceProvisioningService
}

public class CaseInsensitiveDictionary<T> : Dictionary<string, T>
{
   public CaseInsensitiveDictionary() : base(StringComparer.OrdinalIgnoreCase)
   {
   }
}

public class AzureIotHub
{
   [JsonConverter(typeof(JsonStringEnumConverter))]
   public AzureIotHubConnectionType ConnectionType { get; set; }

   public string ConnectionString { get; set; } = string.Empty;

   public AzureDeviceProvisioningService DeviceProvisioningService { get; set; }

   public string DtdlModelId { get; set; } = string.Empty;
}

public class Methods : CaseInsensitiveDictionary<Method>
{
}

public class Method
{
   public string Formatter { get; set; } = string.Empty;

   public string Payload { get; set; } = string.Empty;
}

public class AzureDeviceProvisioningService
{
   public string GlobalDeviceEndpoint { get; set; } = string.Empty;

   public string IdScope { get; set; } = string.Empty;

   public string GroupEnrollmentKey { get; set; } = string.Empty;
}
