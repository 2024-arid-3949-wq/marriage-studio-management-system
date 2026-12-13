namespace MarriageEvent_ADBMS_Project;

public partial class Booking : Form
{
    public Booking()
    {
        InitializeComponent();
        CrudForm.Attach(this, "booking", new[] { ("booking_id", "int", true), ("event_id", "int", true), ("vendor_id", "int", true), ("hall_id", "int", true), ("event_date", "date", true), ("event_time", "time", true), ("advance_payment", "decimal", true), ("remaining_payment", "decimal", true) }, new TextBox[] { txtBookingId, txtEventId, txtVendorId, txtHallId, txtEventDate, txtEventTime, txtAdvancePayment, txtRemainingPayment }, dgvRecords, btnAdd, btnUpdate, btnDelete, btnClear, btnBack);
    }
}
