using finalProject.BL;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace finalProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseFromUserController : ControllerBase
    {

        [HttpGet("getOwnerByBookId/{bookId}")]
        public short GetOwnerByBookId(int bookId)
        {
            PurchaseFromUser purchaseFromUser = new PurchaseFromUser();
            return purchaseFromUser.GetOwnerIdByBookId(bookId);
        }

        [HttpGet("getPurchaseRequestStatus/{bookId}/{buyerID}")]
        public string GetPurchaseRequestStatus(int bookId, int buyerID)
        {
            PurchaseFromUser purchaseFromUser = new PurchaseFromUser();
            return purchaseFromUser.GetPurchaseRequestStatus1(bookId, buyerID);
        }


        [HttpGet("getBuyersId/{ownerID}/{bookId}")]
        public int[] getBuyersId(int ownerID, int bookId)
        {
            PurchaseFromUser purchaseFromUser = new PurchaseFromUser();
            return purchaseFromUser.getBuyerId(ownerID, bookId);
        }

        [HttpGet("getPurchaseRequestsByOwnerId/{ownerId}")]
        public List<PurchaseFromUser> GetPurchaseRequestsByOwnerId(int ownerId)
        {
            PurchaseFromUser purchaseFromUser = new PurchaseFromUser();
            return purchaseFromUser.GetPurchaseRequestsByOwnerId(ownerId);
        }

        [HttpGet("GetApprovedBooksByBuyerId/{buyerId}")]
        public List<int> GetApprovedBooksByBuyerId(int buyerId)
        {
            PurchaseFromUser purchase = new PurchaseFromUser();
            return purchase.GetApprovedBooksByBuyerId(buyerId);
        }

        // POST api/<PurchaseFromUserController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        [HttpPost("createPurchaseRequest")]
        public int CreatePurchaseRequest([FromBody] PurchaseFromUser purchaseRequest)
        {
            return PurchaseFromUser.CreatePurchaseRequest(purchaseRequest.BuyerId, purchaseRequest.OwnerId, purchaseRequest.BookId);
        }


        // PUT api/<PurchaseFromUserController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        [HttpPut("UpdateStatus/{buyerId}/{ownerId}/{bookId}")]
        public int UpdateStatus(int buyerId, int ownerId, int bookId, [FromBody] string statusRequest)
        {
            PurchaseFromUser purchase = new PurchaseFromUser();
            return purchase.UpdateStatus(buyerId, ownerId, bookId, statusRequest);
        }


        [HttpPut("UpdatePendingRequestsToCanceled/{ownerId}/{bookId}/{buyerId}")]
        public int UpdatePendingRequestsToCanceled(int ownerId, int bookId, int buyerId)
        {
            PurchaseFromUser purchase = new PurchaseFromUser();
            return purchase.UpdatePendingRequestsToCanceled(ownerId, bookId, buyerId);
        }

        [HttpDelete("DeleteCanceledRequests/{ownerId}/{bookId}")]
        public bool DeleteCanceledRequests(int ownerId, int bookId)
        {
            PurchaseFromUser purchase = new PurchaseFromUser();
            return purchase.DeleteCanceledRequests(ownerId, bookId);
        }
        
        [HttpDelete("DeleteApprovedRequests/{buyerId}/{bookId}")]
        public bool DeleteApprovedRequests(int buyerId, int bookId)
        {
            PurchaseFromUser purchase = new PurchaseFromUser();
            return purchase.DeleteApprovedRequest(buyerId, bookId);
        }

        [HttpDelete("DeletePendingOrCanceledRequest/{buyerId}/{bookId}")]
        public bool DeletePendingOrCanceledRequest(int buyerId, int bookId)
        {
            PurchaseFromUser purchase = new PurchaseFromUser();
            return purchase.DeletePendingOrCanceledRequest(buyerId, bookId);
        }

        [HttpDelete("DeleteBuyerRequest/{buyerId}/{ownerId}/{bookId}")]
        public bool DeleteBuyerRequest(int buyerId, int ownerId, int bookId)
        {
            PurchaseFromUser purchaseFromUser = new PurchaseFromUser();
            return purchaseFromUser.DeleteBuyerRequest(buyerId, ownerId, bookId);
        }


    }
}
