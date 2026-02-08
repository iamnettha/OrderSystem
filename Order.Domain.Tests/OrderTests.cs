using Order.Domain.Service;
using Xunit;

namespace Order.Domain.Tests;

/// <summary>
/// Unit Tests สำหรับ OrderAggregate
/// ทดสอบพฤติกรรมและ Business Rules ของคำสั่งซื้อ
/// </summary>
public class OrderTests
{
	/// <summary>
	/// ทดสอบ: คำสั่งซื้อใหม่ควรมีสถานะ Draft
	/// </summary>
	[Fact]
	public void New_order_should_be_in_draft_status()
	{
		// Arrange: สร้างคำสั่งซื้อใหม่
		var order = new OrderAggregate();

		// Assert: ตรวจสอบว่าสถานะเป็น Draft
		Assert.Equal(OrderStatus.Draft, order.Status);
	}

	/// <summary>
	/// ทดสอบ: สามารถเพิ่มสินค้าเข้าไปในคำสั่งซื้อ Draft ได้
	/// </summary>
	[Fact]
	public void Can_add_item_to_draft_order()
	{
		// Arrange: สร้างคำสั่งซื้อและสินค้า
		var order = new OrderAggregate();
		var item = new OrderItem("Keyboard", 1, 1000);

		// Act: เพิ่มสินค้า
		order.AddItem(item);

		// Assert: ตรวจสอบว่ามีสินค้า 1 รายการ
		Assert.Single(order.Items);
	}

	/// <summary>
	/// ทดสอบ: ไม่สามารถเพิ่มสินค้าหลังจากยืนยันคำสั่งซื้อแล้ว
	/// </summary>
	[Fact]
	public void Cannot_add_item_after_order_confirmed()
	{
		// Arrange: สร้างคำสั่งซื้อ เพิ่มสินค้า และยืนยัน
		var order = new OrderAggregate();
		order.AddItem(new OrderItem("Mouse", 1, 500));
		order.Confirm();

		// Act & Assert: พยายามเพิ่มสินค้าหลังจากยืนยัน ควรโยน Exception
		Assert.Throws<InvalidOperationException>(() =>
			order.AddItem(new OrderItem("Keyboard", 1, 1000)));
	}

	/// <summary>
	/// ทดสอบ: ราคารวมของคำสั่งซื้อควรเท่ากับผลรวมของราคาสินค้าทั้งหมด
	/// </summary>
	[Fact]
	public void Order_total_amount_should_be_calculated_correctly()
	{
		// Arrange: สร้างคำสั่งซื้อและเพิ่มสินค้า
		var order = new OrderAggregate();
		order.AddItem(new OrderItem("Mouse", 2, 500));      // 1,000
		order.AddItem(new OrderItem("Keyboard", 1, 1000));  // 1,000

		// Act: คำนวณราคารวม
		var total = order.GetTotalAmount();

		// Assert: ตรวจสอบว่าราคารวมเท่ากับ 2,000
		Assert.Equal(2000, total);
	}

	/// <summary>
	/// ทดสอบ: ไม่สามารถยืนยันคำสั่งซื้อที่ไม่มีสินค้า
	/// </summary>
	[Fact]
	public void Cannot_confirm_order_without_items()
	{
		// Arrange: สร้างคำสั่งซื้อว่าง
		var order = new OrderAggregate();

		// Act & Assert: พยายามยืนยันคำสั่งซื้อว่าง ควรโยน Exception
		Assert.Throws<InvalidOperationException>(() => order.Confirm());
	}

	/// <summary>
	/// ทดสอบ: สามารถยืนยันคำสั่งซื้อที่มีสินค้า
	/// </summary>
	[Fact]
	public void Can_confirm_order_with_items()
	{
		// Arrange: สร้างคำสั่งซื้อและเพิ่มสินค้า
		var order = new OrderAggregate();
		order.AddItem(new OrderItem("Monitor", 1, 5000));

		// Act: ยืนยันคำสั่งซื้อ
		order.Confirm();

		// Assert: ตรวจสอบว่าสถานะเป็น Confirmed
		Assert.Equal(OrderStatus.Confirmed, order.Status);
	}

	/// <summary>
	/// ทดสอบ: ไม่สามารถยกเลิกคำสั่งซื้อที่ได้รับการยืนยัน
	/// </summary>
	[Fact]
	public void Cannot_cancel_confirmed_order()
	{
		// Arrange: สร้างคำสั่งซื้อ เพิ่มสินค้า และยืนยัน
		var order = new OrderAggregate();
		order.AddItem(new OrderItem("Monitor", 1, 5000));
		order.Confirm();

		// Act & Assert: พยายามยกเลิก Confirmed Order ควรโยน Exception
		Assert.Throws<InvalidOperationException>(() => order.Cancel());
	}

	/// <summary>
	/// ทดสอบ: สามารถยกเลิกคำสั่งซื้อ Draft
	/// </summary>
	[Fact]
	public void Can_cancel_draft_order()
	{
		// Arrange: สร้างคำสั่งซื้อ Draft
		var order = new OrderAggregate();

		// Act: ยกเลิกคำสั่งซื้อ
		order.Cancel();

		// Assert: ตรวจสอบว่าสถานะเป็น Cancelled
		Assert.Equal(OrderStatus.Cancelled, order.Status);
	}

	/// <summary>
	/// ทดสอบ: สร้าง OrderItem ด้วยจำนวนไม่ถูกต้องควรโยน Exception
	/// </summary>
	[Fact]
	public void Creating_item_with_invalid_quantity_should_throw()
	{
		// Act & Assert: สร้าง OrderItem ด้วยจำนวน 0 ควรโยน Exception
		Assert.Throws<ArgumentException>(() =>
			new OrderItem("Mouse", 0, 500));
	}

	/// <summary>
	/// ทดสอบ: สร้าง OrderItem ด้วยราคาไม่ถูกต้องควรโยน Exception
	/// </summary>
	[Fact]
	public void Creating_item_with_invalid_price_should_throw()
	{
		// Act & Assert: สร้าง OrderItem ด้วยราคา 0 ควรโยน Exception
		Assert.Throws<ArgumentException>(() =>
			new OrderItem("Mouse", 1, 0));
	}
}