using finalProject.DAL;
using System.Data.SqlClient;
using System.Data;

namespace finalProject.BL
{
    public class PurchaseFromUser
    {
        int id;
        short buyerId;
        short ownerId;
        int bookId;
        string statusRequest = "Pending";

        // Constructor with parameters
        public PurchaseFromUser(int id, short buyerId, short ownerId, int bookId, string statusRequest)
        {
            Id = id;
            BuyerId = buyerId;
            OwnerId = ownerId;
            BookId = bookId;
            StatusRequest = statusRequest;
        }

        // Default constructor
        public PurchaseFromUser() { }

        // Properties with getters and setters
        public int Id { get => id; set => id = value; }
        public short BuyerId { get => buyerId; set => buyerId = value; }
        public short OwnerId { get => ownerId; set => ownerId = value; }
        public int BookId { get => bookId; set => bookId = value; }
        public string StatusRequest { get => statusRequest; set => statusRequest = value; }

        public static int CreatePurchaseRequest(int buyerId, int ownerId, int bookId)
        {
            DBservices dbs = new DBservices();
            return dbs.CreatePurchaseRequest(buyerId, ownerId, bookId);
        }

        public short GetOwnerIdByBookId(int bookId)
        {
            DBservices dbs = new DBservices();
            return dbs.GetOwnerIdByBookId(bookId);
        }

        public string GetPurchaseRequestStatus1(int bookId, int buyerId)
        {
            DBservices dbs = new DBservices();
            return dbs.GetPurchaseRequestStatus2(bookId, buyerId);
        }

        public int[] getBuyerId(int ownerID, int bookId)
        {
            DBservices dbs = new DBservices();
            return dbs.GetBuyerIds(ownerID, bookId);
        }

        public List<PurchaseFromUser> GetPurchaseRequestsByOwnerId(int ownerId)
        {
            DBservices dbs = new DBservices();
            return dbs.GetPurchaseRequestsByOwnerId(ownerId);
        }

        public int UpdateStatus(int buyerId, int ownerId, int bookId, string statusRequest)
        {
            DBservices dbs = new DBservices();
            return dbs.UpdatePurchaseRequestStatus(buyerId, ownerId, bookId, statusRequest);
        }

        public int UpdatePendingRequestsToCanceled(int ownerId, int bookId, int buyerId)
        {
            DBservices dbs = new DBservices();
            return dbs.UpdatePendingRequestsToCanceled(ownerId, bookId, buyerId);
        }

        public List<int> GetApprovedBooksByBuyerId(int buyerId)
        {
            DBservices dbs = new DBservices();
            return dbs.GetApprovedBooksByBuyerId(buyerId);
        }

        public bool DeleteCanceledRequests(int ownerId, int bookId)
        {
            DBservices dbs = new DBservices();
            return dbs.DeleteCanceledRequests(ownerId, bookId);
        }

        public bool DeleteApprovedRequest(int buyerId, int bookId)
        {
            DBservices dbs = new DBservices();
            return dbs.DeleteApprovedRequests(buyerId, bookId);
        }
        public bool DeletePendingOrCanceledRequest(int buyerId, int bookId)
        {
            DBservices dbs = new DBservices();
            return dbs.DeletePendingOrCanceledRequest(buyerId, bookId);
        }

        public bool DeleteBuyerRequest(int buyerId, int ownerId, int bookId)
        {
            DBservices dbs = new DBservices();
            return dbs.RemoveBuyerPurchaseRequest(buyerId, ownerId, bookId);
        }

    }
}
