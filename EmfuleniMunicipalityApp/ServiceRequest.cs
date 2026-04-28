using System;

namespace EmfuleniMunicipalityApp
{
    public class ServiceRequest
    {
        public Resident RequestResident { get; set; }
        public string RequestType { get; set; }
        public int PriorityLevel { get; set; }
        public int SeverityLevel { get; set; }
        public double EstimatedResolutionHours { get; set; }

        public ServiceRequest(Resident resident, string type, int priority, int severity, double hours)
        {
            RequestResident = resident;
            RequestType = type;
            PriorityLevel = priority;
            SeverityLevel = severity;
            EstimatedResolutionHours = hours;
        }
    }
}