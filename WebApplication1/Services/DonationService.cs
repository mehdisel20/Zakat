using Coopzakat.Data;
using Coopzakat.Model;
using Coopzakat.Repositories;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Text.Json;
using WebApplication1.Data;
using WebApplication1.Model;

namespace Coopzakat.Services
{
    public class DonationService : IDonationService
    {
        IDonationRepository _donationRepository { get; set; }
        //IArchiveDonationsRepository _archiveDonationsRepository { get; set; }
        public DonationService(IDonationRepository donationRepository )
        { _donationRepository = donationRepository;
        }
        public async Task makeRequestAsync(int[] id, string token, string endpoint)
        {
            HttpClient httpClient = new HttpClient();

            var json = JsonSerializer.Serialize(id);

            // Create a new HttpRequestMessage
            var request = new HttpRequestMessage(HttpMethod.Post, "https://localhost:44349/transactions/" + endpoint)
            {
                Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
            };

            // Add the JWT Bearer token to the request headers
            //request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJhZG1pbiIsImp0aSI6IjQwN2EzYjk4LTVmOTctNDhmNy1hMzI2LTM2MmYwZTVlYjkwNyIsImVtYWlsIjoiYWRtaW5AbWFpbC5jb20iLCJTb2NpYWxOdW1iZXIiOiIzNDQ0MTEiLCJDaWYiOiIzMDRiZDQ2Yi0xYzhhLTQzYzYtOTZlMC0wYjBkOGViZGMyMjQiLCJyb2xlcyI6WyJBRE1JTiIsIlVTRVIiXSwiZXhwIjoxNjc5ODQyNDQzLCJpc3MiOiJjb29waGFsYWwiLCJhdWQiOiJJY29vcGhhbGFsIn0.gv8biHWiSfBfZTk1M-K_Sp9NRURAc28nak9eGMHmTzM");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Send the request to the API endpoint
            var response = await httpClient.SendAsync(request);

        }
        public async Task<IEnumerable<object>> FindBy(string value)
        {
            IEnumerable<object> users = await _donationRepository.SelectBy(value);
            if (users == null)
            {
                throw new Exception("No existe usuarios con este valor");
            }

            return users;
        }
        public async Task<Response> AddDonation(DonationPost donation)
        {
            var u = await _donationRepository.InsertDonation(donation);
            if (u != null)
            {
                return new Response() { Message = u, Status = "Success" };
            }
            else { return new Response() { Message = "Donation Insert Failed", Status = "Failed" }; }
        }
        public async Task<Response> AddProjects(ProjectPost projectPost)
        {
            var u = await _donationRepository.InsertProjects(projectPost);
            if (u != null)
            {
                return new Response() { Message = u, Status = "Success" };
            }
            else { return new Response() { Message = "Project Insert Failed", Status = "Failed" }; }
        }

        /* public async Task<Response> DeleteDonation(int[] id)
         {
             var u = await _donationRepository.DeleteDonation(id);
             if (u == "Success")
             {
                 foreach (var donationId in id)
                 {
                     // Ajouter la donation à la table d'archives
                     await _archiveDonationsRepository.AddArchiveDonation(donationId);
                 }
                 return new Response() { Message = "Donation Deleted Successfully", Status = "Success" };
             }
             else { return new Response() { Message = "Donation Delete Failed", Status = "Failed" }; }
         }*/


        /*public async Task<Response> DeleteDonation(int[] ids)
        {
            foreach (var donationId in ids)
            {
                var donationToDelete = await _donationRepository.GetDonationById(donationId);
                if (donationToDelete != null)
                {
                    // Archiver la donation avant de la supprimer
                    //await _archiveDonationsRepository.AddArchiveDonation(donationToDelete);

                    // Supprimer la donation de la table principale
                    await _donationRepository.DeleteDonation(ids);
                }
                else
                {
                    return new Response() { Message = "Donation not found", Status = "Failed" };
                }
            }

            return new Response() { Message = "Donation(s) deleted and archived successfully", Status = "Success" };
        }
        */

        /*public async Task<Response> DeleteDonation(int id)
        {
            var response = await _donationRepository.DeleteDonation(id);
            if (response == "Success")
            {
                return new Response { Status = "Success", Message = "Donation deleted successfully" };
            }
            else
            {
                return new Response { Status = "Failed", Message = "Failed to delete donation" };
            }
        }*/
        /* public async Task<Response> ArchiveDonation(int donationId)
         {
             var result = await _donationRepository.ArchiveDonation(donationId);

             if (result == "Success")
             {
                 return new Response() { Message = "Donation Archived Successfully", Status = "Success" };
             }
             else
             {
                 return new Response() { Message = "Failed to Archive Donation", Status = "Failed" };
             }
         }
        */

        public async Task<Response> DeleteAndArchiveDonation(int donationId)
        {
            var result =  await _donationRepository.DeleteAndArchiveDonation(donationId);
            if (result.Equals("Success"))
            {
                return new Response() { Message = "Success", Status = "Success" };
            }
            else
            {
                return new Response() { Message = "Failed to Archive Donation", Status = "Failed" };
            }
        }


        public async Task<object> GetAllArchivedDonations()
        {
            return await _donationRepository.GetAllArchivedDonations();
        }


        public async Task<Response> DeleteProjects(int id)
        {
            var u = await _donationRepository.DeleteProjects(id);
            if (u == "Success")
            {
                return new Response() { Message = "Project Deleted Successfully", Status = "Success" };
            }
            else { return new Response() { Message = "Project Delete Failed", Status = "Failed" }; }
        }

        public async Task<Response> UpdateDonation(DonationModel donation)
        {
            //  if(u== "Success") {
            return new Response() { Message = "Donation Updated Successfully", Status = "Success" };
            //  }else { return new Response() { Message = "Donation Update Failed", Status = "Failed" }; }
        }

        public async Task<object> GetDonationsByUserId([FromQuery] PaginationFilter filter)
        {
            return await _donationRepository.GetDonationsByUserId(filter);


        }
        public async Task<object> GetAllDonations(PaginationFilter filter)
        {
            var donations = await _donationRepository.GetAllDonations(filter);

            return donations;
        }
        public async Task<object> GetProjects()
        {
            var donations = await _donationRepository.GetProjects();

            return donations;
        }

        public async Task<Response> ValidateDonations(int[] id)
        {

            var b = await _donationRepository.ValidateDonations(id);
            if (b) { return new Response() { Message = "Donation Status Updated ", Status = "Success" }; }
            else
            {
                return new Response() { Message = "Donation Status Update Failed", Status = "Failed" };
            }
        }
        public async Task<Response> RejectDonations(int[] id)
        {

            var b = await _donationRepository.RejectDonations(id);
            if (b) { return new Response() { Message = "Donation Status Updated ", Status = "Success" }; }
            else
            {
                return new Response() { Message = "Donation Status Update Failed", Status = "Failed" };
            }
        }

        public async Task<Response> UpdateProjects(UpdateProjectModel updateProjectModel)
        {
            var result = await  _donationRepository.UpdateProjects(updateProjectModel);
            if (result == "Success") { return new Response() { Message = "Project Updated ", Status = "Success" }; }
            else if (result == "Failed")
            {
                return new Response() { Message = "Project Update Failed", Status = "Failed" };
            }
            else return new Response() { Message = "Debe ingresar una cantidad inferior o igual al pago total", Status = "Failed" };
        }
    }
}
