using ContainerBoxSolution;
using CubiScanGlobal.API.App_Start;
using CubiScanGlobal.API.Models;
using CubiScanGlobal.Common.ViewModels;
using CubiScanGlobal.Data.Interface;
using System;
using System.Collections.Generic;
using System.Web.Configuration;
using System.Web.Http;
using System.Linq;

namespace CubiScanGlobal.API.Controllers
{
    public class MasterController : ApiController
    {
        IMaster _masterRepo;
        public MasterController(IMaster masterRepo)
        {
            _masterRepo = masterRepo;
        }

        [HttpPost]
        public IHttpActionResult GetRegions()
        {
            return Ok(_masterRepo.GetRegions());
        }

        [HttpPost]
        [JWTAuthenticationFilter]
        public IHttpActionResult ItemFeatures(RegionVM objModel)
        {
            return Ok(_masterRepo.GetItemFeatures(objModel));
        }

        [HttpPost]
        [JWTAuthenticationFilter]
        public IHttpActionResult SaveSetting(SettingVM objModel)
        {
            return Ok(_masterRepo.SaveSetting(objModel));
        }
        [HttpPost]
        public IHttpActionResult GetShippingMethods(ShippingMethodSearchVM objModel)
        {
            return Ok(_masterRepo.GetShippingMethods(objModel));
        }
        [HttpPost]
        public IHttpActionResult GetPNPPrice(ShippingMethodSearchVM objModel)
        {
            return Ok(_masterRepo.GetPNPPrice(objModel));
        }

        /// <summary>
        /// This api is use to get container box suggestion for invoice list 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public IHttpActionResult GetContainerBox(ContainerBoxVM containerBoxVM)
        {
            ContainerPackingRequest request = new ContainerPackingRequest();
            List<ContainerBoxSolutionVM> result = new List<ContainerBoxSolutionVM>();
            int suggestion = Convert.ToInt32(WebConfigurationManager.AppSettings["ContainerBoxSuggestion"]);

            if(_masterRepo.GetRegionById(containerBoxVM.RegionId) == null || string.IsNullOrEmpty(_masterRepo.GetRegionById(containerBoxVM.RegionId).R_Name))
                return Ok("Region code is not valid.");
            //Get containers
            request.Containers = _masterRepo.GetContainerBox(containerBoxVM.RegionId);
            if(request.Containers == null || request.Containers.Count <= 0)
                return Ok("Container boxes not found for this region code.");
            foreach (var invoice in containerBoxVM.Invoices)
            {
                string itemcodestr = string.Format("'{0}'", string.Join("','", invoice.Iteams.Select(i => i.ItemCode)));
                //Get data container and items dimensions
                List<ItemDimensionsResult> lstItemDimensionsResult = _masterRepo.GetItemDimensionsByItemCode(containerBoxVM.RegionId, invoice.Iteams);
                request.ItemsToPack = lstItemDimensionsResult.Select(m => new ItemScan() { ID = m.SNO, Name = m.ItemTVName, Dim1 = m.PLength, Dim2 = m.PWidth, Dim3 = m.PHeight, volume = (m.PLength * m.PWidth * m.PHeight), Quantity = invoice.Iteams.FirstOrDefault(x => x.ItemCode == m.ItemCode).ItemQuantity }).ToList();
                if (request.ItemsToPack == null || request.ItemsToPack.Count <= 0)
                    return Ok("No dimension found for these items code.");

                List<ContainerPackingResult> containerResult = PackingService.Pack(request.Containers, request.ItemsToPack, suggestion);
                ContainerBoxSolutionVM containerBoxSolutionVM = new ContainerBoxSolutionVM();
                containerBoxSolutionVM.InvoiceNumber = invoice.InvoiceNumber;
                containerBoxSolutionVM.BoxSolution = string.Format("'{0}'", string.Join("','", containerResult.Select(i => i.ContainerName)));
                result.Add(containerBoxSolutionVM);
            }
            return Ok(result);
        }
    }
}