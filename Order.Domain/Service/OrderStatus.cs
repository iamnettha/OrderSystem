namespace Order.Domain.Service;

/// <summary>
/// แสดงสถานะของคำสั่งซื้อในระบบ
/// </summary>
public enum OrderStatus
{
	/// <summary>
	/// สถานะร่าง - คำสั่งซื้อเพิ่งสร้างขึ้น ยังสามารถแก้ไขได้
	/// </summary>
	Draft,

	/// <summary>
	/// สถานะยืนยัน - คำสั่งซื้อได้รับการยืนยัน ไม่สามารถแก้ไขได้อีก
	/// </summary>
	Confirmed,

	/// <summary>
	/// สถานะยกเลิก - คำสั่งซื้อถูกยกเลิก
	/// </summary>
	Cancelled
}