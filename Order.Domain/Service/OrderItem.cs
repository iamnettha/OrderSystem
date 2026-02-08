namespace Order.Domain.Service;

/// <summary>
/// แสดงรายการสินค้าหนึ่งรายการในคำสั่งซื้อ
/// เป็น Value Object ที่ไม่เปลี่ยนแปลง (Immutable)
/// </summary>
public class OrderItem
{
	/// <summary>
	/// ชื่อของสินค้า
	/// </summary>
	public string ProductName { get; }

	/// <summary>
	/// จำนวนสินค้า
	/// </summary>
	public int Quantity { get; }

	/// <summary>
	/// ราคาต่อหน่วยของสินค้า
	/// </summary>
	public decimal UnitPrice { get; }

	/// <summary>
	/// สร้าง OrderItem ใหม่ พร้อมการตรวจสอบข้อมูล
	/// </summary>
	/// <param name="productName">ชื่อสินค้า (ต้องไม่ว่างเปล่า)</param>
	/// <param name="quantity">จำนวนสินค้า (ต้องมากกว่า 0)</param>
	/// <param name="unitPrice">ราคาต่อหน่วย (ต้องมากกว่า 0)</param>
	/// <exception cref="ArgumentException">ถ้าข้อมูลไม่ถูกต้อง</exception>
	public OrderItem(string productName, int quantity, decimal unitPrice)
	{
		// ตรวจสอบว่าชื่อสินค้าไม่เป็นค่าว่างเปล่า
		if (string.IsNullOrWhiteSpace(productName))
			throw new ArgumentException("Product name is required");

		// ตรวจสอบว่าจำนวนสินค้ามากกว่า 0
		if (quantity <= 0)
			throw new ArgumentException("Quantity must be greater than zero");

		// ตรวจสอบว่าราคาต่อหน่วยมากกว่า 0
		if (unitPrice <= 0)
			throw new ArgumentException("Unit price must be greater than zero");

		// เก็บค่าที่ผ่านการตรวจสอบแล้ว
		ProductName = productName;
		Quantity = quantity;
		UnitPrice = unitPrice;
	}

	/// <summary>
	/// คำนวณราคารวมของสินค้านี้ (จำนวน × ราคาต่อหน่วย)
	/// </summary>
	/// <returns>ราคารวม</returns>
	/// <example>
	/// ถ้า Quantity = 2, UnitPrice = 500 → คืนค่า 1,000
	/// </example>
	public decimal GetTotalPrice()
		=> Quantity * UnitPrice;
}