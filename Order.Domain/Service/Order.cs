namespace Order.Domain.Service;

/// <summary>
/// Aggregate Root ที่แสดงถึงคำสั่งซื้อในระบบ
/// จัดการรายการสินค้า สถานะ และ Business Rules ของคำสั่งซื้อ
/// </summary>
public class OrderAggregate
{
	/// <summary>
	/// รายการเก็บสินค้าของคำสั่งซื้อ
	/// </summary>
	private readonly List<OrderItem> _items = new();

	/// <summary>
	/// หมายเลขเอกลักษณ์ของคำสั่งซื้อ (ไม่เปลี่ยนแปลง)
	/// สร้างด้วย Guid ใหม่เมื่อสร้าง OrderAggregate
	/// </summary>
	public Guid Id { get; } = Guid.NewGuid();

	/// <summary>
	/// สถานะของคำสั่งซื้อ (เริ่มต้นเป็น Draft)
	/// สามารถเปลี่ยนแปลงได้เมื่อเรียก Confirm() หรือ Cancel()
	/// </summary>
	public OrderStatus Status { get; private set; } = OrderStatus.Draft;

	/// <summary>
	/// ดึงรายการสินค้าทั้งหมด (อ่านอย่างเดียว ไม่สามารถแก้ไขจากข้างนอกได้)
	/// </summary>
	public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

	/// <summary>
	/// เพิ่มสินค้าหนึ่งรายการเข้าไปในคำสั่งซื้อ
	/// ตรวจสอบว่าคำสั่งซื้อต้องอยู่ในสถานะ Draft เท่านั้น
	/// </summary>
	/// <param name="item">สินค้าที่ต้องการเพิ่ม</param>
	/// <exception cref="InvalidOperationException">
	/// ถ้าคำสั่งซื้อไม่อยู่ในสถานะ Draft 
	/// (ได้รับการยืนยันหรือยกเลิกแล้ว)
	/// </exception>
	/// <example>
	/// var order = new OrderAggregate();
	/// var item = new OrderItem("Mouse", 1, 500);
	/// order.AddItem(item); // สำเร็จ
	/// order.Confirm();
	/// order.AddItem(item); // โยน Exception
	/// </example>
	public void AddItem(OrderItem item)
	{
		// ตรวจสอบว่าสถานะเป็น Draft หรือไม่
		if (Status != OrderStatus.Draft)
			throw new InvalidOperationException("Cannot add items after confirmation");

		// เพิ่มสินค้าลงในรายการ
		_items.Add(item);
	}

	/// <summary>
	/// คำนวณราคาทั้งหมดของสินค้าทั้งหมดในคำสั่งซื้อ
	/// </summary>
	/// <returns>ราคารวมของสินค้าทั้งหมด</returns>
	/// <example>
	/// order.AddItem(new OrderItem("Mouse", 2, 500));    // 1,000
	/// order.AddItem(new OrderItem("Keyboard", 1, 1000)); // 1,000
	/// order.GetTotalAmount(); // คืนค่า 2,000
	/// </example>
	public decimal GetTotalAmount()
		=> _items.Sum(i => i.GetTotalPrice());

	/// <summary>
	/// ยืนยันคำสั่งซื้อ เปลี่ยนสถานะจาก Draft เป็น Confirmed
	/// ตรวจสอบว่าต้องมีสินค้าอย่างน้อย 1 รายการ
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// ถ้าคำสั่งซื้อไม่มีสินค้าเลย
	/// </exception>
	/// <remarks>
	/// หลังจากยืนยันแล้ว ไม่สามารถเพิ่ม/ลบสินค้าได้อีก
	/// </remarks>
	public void Confirm()
	{
		// ตรวจสอบว่ามีสินค้าอย่างน้อย 1 รายการ
		if (!_items.Any())
			throw new InvalidOperationException("Cannot confirm order without items");

		// เปลี่ยนสถานะเป็น Confirmed
		Status = OrderStatus.Confirmed;
	}

	/// <summary>
	/// ยกเลิกคำสั่งซื้อ เปลี่ยนสถานะเป็น Cancelled
	/// ไม่สามารถยกเลิกได้ถ้าคำสั่งซื้อได้รับการยืนยัน (Confirmed)
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// ถ้าคำสั่งซื้ออยู่ในสถานะ Confirmed
	/// </exception>
	/// <remarks>
	/// สามารถยกเลิก Draft หรือ Cancelled order ได้
	/// </remarks>
	public void Cancel()
	{
		// ตรวจสอบว่าไม่อยู่ในสถานะ Confirmed
		if (Status == OrderStatus.Confirmed)
			throw new InvalidOperationException("Confirmed order cannot be cancelled");

		// เปลี่ยนสถานะเป็น Cancelled
		Status = OrderStatus.Cancelled;
	}
}