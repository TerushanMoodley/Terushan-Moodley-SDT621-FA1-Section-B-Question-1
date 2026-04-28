using System;
using System.Collections.Generic;
using System.Linq;

namespace EmfuleniMunicipalityApp
{
   
    /// Manages the processing, calculation, and reporting of municipal service requests.
    
    public class UtilitiesManager
    {
        // Lists to keep track of requests that need processing and those that are completed
        private List<ServiceRequest> pendingRequests = new List<ServiceRequest>();
        private List<ServiceRequest> resolvedRequests = new List<ServiceRequest>();

        
        /// Adds a new service request to the pending queue.
        
        /// <param name="request">The service request to add.</param>
        public void AddRequest(ServiceRequest request)
        {
            pendingRequests.Add(request);
        }

        
        /// Calculates how urgent a request is based on its priority and severity.
        
        /// <param name="request">The service request to evaluate.</param>
        /// <returns>A calculated double representing the urgency score.</returns>
        public double CalculateUrgencyScore(ServiceRequest request)
        {
            // Multiplies the base score by 2 as a weighting factor for urgency
            return (request.PriorityLevel * request.SeverityLevel) * 2;
        }

        
        /// Calculates the impact of the issue on the specific household's utility usage.
       
        /// <param name="request">The service request to evaluate.</param>
        /// <returns>A calculated double representing the household impact.</returns>
        public double CalculateHouseholdImpact(ServiceRequest request)
        {
            // Treats severity as a percentage (out of 10) applied to the monthly usage
            return request.RequestResident.MonthlyUtilityUsage * (request.SeverityLevel / 10.0);
        }

       
        /// Calculates the adjusted estimated time to resolve the request.
       
        /// <param name="request">The service request to evaluate.</param>
        /// <returns>The adjusted resolution time in hours.</returns>
        public double CalculateAdjustedResolution(ServiceRequest request)
        {
            // Adds the priority level to the base estimated hours (higher priority = more buffer time added)
            return request.EstimatedResolutionHours + request.PriorityLevel;
        }

        
        /// Processes all pending requests in the queue one by one.
       
        public void ProcessRequests()
        {
            // Continue processing as long as there are items in the pending list
            while (pendingRequests.Count > 0)
            {
                // Grab the first request in the queue (FIFO - First In, First Out)
                ServiceRequest currentRequest = pendingRequests[0];
                pendingRequests.RemoveAt(0);

                // Output the report to the console
                GenerateReport(currentRequest);

                // Move the processed request to the resolved list
                resolvedRequests.Add(currentRequest);
            }
        }

        
        /// Generates and prints a detailed report for a single service request.
        
        /// <param name="request">The service request to report on.</param>
        public void GenerateReport(ServiceRequest request)
        {
            Console.WriteLine();
            Console.WriteLine("==== Service Report ====");
            Console.WriteLine($"Resident: {request.RequestResident.Name}");
            Console.WriteLine($"Service Type: {request.RequestType}");
            Console.WriteLine($"Urgency Score: {CalculateUrgencyScore(request)}");
            Console.WriteLine($"Adjusted Resolution: {CalculateAdjustedResolution(request)} hours");
            // Outputs the impact score formatted to 2 decimal places (F2)
            Console.WriteLine($"Household Impact Score: {CalculateHouseholdImpact(request):F2}");
        }

       
        /// Generates a final summary highlighting the most critical issue resolved.
       
        public void GenerateFinalSummary()
        {
            // Guard clause: Exit the method if no requests were processed to prevent errors
            if (resolvedRequests.Count == 0) return;

            // Uses LINQ to sort the resolved requests by urgency score in descending order, then grabs the top one
            ServiceRequest highestPriority = resolvedRequests.OrderByDescending(r => CalculateUrgencyScore(r)).First();

            // Print the final summary details for the highest priority issue
            Console.WriteLine();
            Console.WriteLine("==== FINAL MUNICIPAL SUMMARY ====");
            Console.WriteLine("Highest priority issue:");
            Console.WriteLine($"Resident: {highestPriority.RequestResident.Name}");
            Console.WriteLine($"Service Type: {highestPriority.RequestType}");
            Console.WriteLine($"Urgency Score: {CalculateUrgencyScore(highestPriority)}");
            Console.WriteLine($"Adjusted Resolution: {CalculateAdjustedResolution(highestPriority)} hours");
            Console.WriteLine($"Household Impact Score: {CalculateHouseholdImpact(highestPriority):F2}");
            Console.WriteLine();
            Console.WriteLine("Thank you for using the Emfuleni Municipality Service Desk.");
        }
    }
}