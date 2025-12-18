namespace HillerødSejlklub
{
    public class Booking
    {
        public string BookingId { get; set; }    
        public int BoatId { get; set; }          
        public int MedlemskabId { get; set; }    
        public DateTime StartTid { get; set; }  
        public DateTime SlutTid { get; set; }    
        public string Destination { get; set; }  
        public string Status { get; set; }  

        public Booking(string bookingId, int boatId, int medlemskabId, DateTime startTid, DateTime slutTid, string destination)
        {
            BookingId = bookingId;
            BoatId = boatId;
            MedlemskabId = medlemskabId;
            StartTid = startTid;
            SlutTid = slutTid;
            Destination = destination;
            Status = "Aktiv";
            
        }

        public void AfslutBooking()
        {
            Status = "Afsluttet";
        }

        public override string ToString()
        {
            return "Booking ID: " + BookingId +
                   " | Båd ID: " + BoatId +
                   " | Medlem ID: " + MedlemskabId +
                   " | Fra: " + StartTid +
                   " | Til: " + SlutTid +
                   " | Destination: " + Destination +
                   " | Status: " + Status;
                       ;
        }
    }
}