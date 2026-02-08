using Order.Domain.Service;
using Xunit;

namespace Order.Domain.Tests;

/// <summary>
/// Unit Tests สำหรับ OrderService
/// ทดสอบการประสานงานระหว่าง OrderService กับ OrderAggregate และ Repository
/// </summary>
public class OrderServiceTests
{
	/// <summary>
	/// ทดสอบ: สามารถเพิ่มสินค้าผ่าน OrderService
	/// </summary>
	[Fact]
	public void Can_add_item_via_service()
	{
		// Arrange: สร้าง Repository, คำสั่งซื้อ, และ Service
		var repo = new FakeOrderRepository();
		var order = new OrderAggregate();
		repo.Seed(order);

		var service = new OrderService(repo);

		// Act: เพิ่มสินค้าผ่าน Service
		service.AddItem(order.Id, new OrderItem("Mouse", 1, 500));

		// Assert: ตรวจสอบว่ามีสินค้า 1 รายการ
		Assert.Single(order.Items);
	}

	/// <summary>
	/// ทดสอบ: พยายามเพิ่มสินค้าลงในคำสั่งซื้อที่ไม่มีอยู่ควรโยน Exception
	/// </summary>
	[Fact]
	public void Adding_item_to_non_existing_order_should_throw()
	{
		// Arrange: สร้าง Service ด้วย Repository ว่าง
		var service = new OrderService(new FakeOrderRepository());

		// Act & Assert: พยายามเพิ่มสินค้าด้วย ID ที่ไม่มี ควรโยน Exception
		Assert.Throws<InvalidOperationException>(() =>
			service.AddItem(Guid.NewGuid(), new OrderItem("Mouse", 1, 500)));
	}

	/// <summary>
	/// ทดสอบ: สามารถยืนยันคำสั่งซื้อผ่าน OrderService
	/// </summary>
	[Fact]
	public void Can_confirm_order_via_service()
	{
		// Arrange: สร้าง Repository, คำสั่งซื้อ, เพิ่มสินค้า และ Service
		var repo = new FakeOrderRepository();
		var order = new OrderAggregate();
		order.AddItem(new OrderItem("Keyboard", 1, 1000));
		repo.Seed(order);

		var service = new OrderService(repo);

		// Act: ยืนยันคำสั่งซื้อผ่าน Service
		service.ConfirmOrder(order.Id);

		// Assert: ตรวจสอบว่าสถานะเป็น Confirmed
		Assert.Equal(OrderStatus.Confirmed, order.Status);
	}

	/// <summary>
	/// ทดสอบ: ไม่สามารถยืนยันคำสั่งซื้อที่ไม่มีสินค้าผ่าน Service
	/// </summary>
	[Fact]
	public void Cannot_confirm_order_without_items_via_service()
	{
		// Arrange: สร้าง Repository, คำสั่งซื้อว่าง และ Service
		var repo = new FakeOrderRepository();
		var order = new OrderAggregate();
		repo.Seed(order);

		var service = new OrderService(repo);

		// Act & Assert: พยายามยืนยันคำสั่งซื้อว่าง ควรโยน Exception
		Assert.Throws<InvalidOperationException>(() =>
			service.ConfirmOrder(order.Id));
	}

	/// <summary>
	/// ทดสอบ: พยายามยืนยันคำสั่งซื้อที่ไม่มีอยู่ควรโยน Exception
	/// </summary>
	[Fact]
	public void Confirm_non_existing_order_should_throw()
	{
		// Arrange: สร้าง Service ด้วย Repository ว่าง
		var service = new OrderService(new FakeOrderRepository());

		// Act & Assert: พยายามยืนยัน ID ที่ไม่มี ควรโยน Exception
		Assert.Throws<InvalidOperationException>(() =>
			service.ConfirmOrder(Guid.NewGuid()));
	}

	/// <summary>
	/// ทดสอบ: สามารถดึงราคารวมของสินค้าผ่าน OrderService
	/// </summary>
	[Fact]
	public void Can_get_total_amount_via_service()
	{
		// Arrange: สร้าง Repository, คำสั่งซื้อ, เพิ่มสินค้า และ Service
		var repo = new FakeOrderRepository();
		var order = new OrderAggregate();
		order.AddItem(new OrderItem("Mouse", 2, 500));  // 1,000
		repo.Seed(order);

		var service = new OrderService(repo);

		// Act: ดึงราคารวมผ่าน Service
		var total = service.GetTotalAmount(order.Id);

		// Assert: ตรวจสอบว่าราคารวมเท่ากับ 1,000
		Assert.Equal(1000, total);
	}

	/// <summary>
	/// ทดสอบ: ราคารวมของคำสั่งซื้อว่างควรเป็น 0
	/// </summary>
	[Fact]
	public void Total_amount_of_empty_order_should_be_zero()
	{
		// Arrange: สร้าง Repository, คำสั่งซื้อว่าง และ Service
		var repo = new FakeOrderRepository();
		var order = new OrderAggregate();
		repo.Seed(order);

		var service = new OrderService(repo);

		// Act: ดึงราคารวมของคำสั่งซื้อว่าง
		var total = service.GetTotalAmount(order.Id);

		// Assert: ตรวจสอบว่าราคารวมเป็น 0
		Assert.Equal(0, total);
	}

	/// <summary>
	/// ทดสอบ: พยายามดึงราคารวมของคำสั่งซื้อที่ไม่มี ควรโยน Exception
	/// </summary>
	[Fact]
	public void Get_total_of_non_existing_order_should_throw()
	{
		// Arrange: สร้าง Service ด้วย Repository ว่าง
		var service = new OrderService(new FakeOrderRepository());

		// Act & Assert: พยายามดึงราคารวม ID ที่ไม่มี ควรโยน Exception
		Assert.Throws<InvalidOperationException>(() =>
			service.GetTotalAmount(Guid.NewGuid()));
	}

	/// <summary>
	/// ทดสอบ: OrderService ต้องเคารพ Business Rules ของ OrderAggregate
	/// ไม่สามารถเพิ่มสินค้าลงในคำสั่งซื้อที่ได้รับการยืนยัน
	/// </summary>
	[Fact]
	public void Service_should_respect_domain_rules()
	{
		// Arrange: สร้าง Repository, คำสั่งซื้อ, เพิ่มสินค้า ยืนยัน และ Service
		var repo = new FakeOrderRepository();
		var order = new OrderAggregate();
		order.AddItem(new OrderItem("Monitor", 1, 5000));
		order.Confirm();  // ยืนยันคำสั่งซื้อ
		repo.Seed(order);

		var service = new OrderService(repo);

		// Act & Assert: พยายามเพิ่มสินค้าลงใน Confirmed Order ควรโยน Exception
		Assert.Throws<InvalidOperationException>(() =>
			service.AddItem(order.Id, new OrderItem("Mouse", 1, 500)));
	}

	/// <summary>
	/// ทดสอบ: OrderService ต้องบันทึกการเปลี่ยนแปลงกลับไปยัง Repository
	/// </summary>
	[Fact]
	public void Order_should_be_saved_after_operation()
	{
		// Arrange: สร้าง Repository, คำสั่งซื้อ และ Service
		var repo = new FakeOrderRepository();
		var order = new OrderAggregate();
		repo.Seed(order);

		var service = new OrderService(repo);

		// Act: เพิ่มสินค้าผ่าน Service
		service.AddItem(order.Id, new OrderItem("Mouse", 1, 500));

		// Assert: ตรวจสอบว่าการเปลี่ยนแปลงถูกบันทึกใน Repository
		var savedOrder = repo.GetById(order.Id);
		Assert.NotNull(savedOrder);
		Assert.Single(savedOrder!.Items);
	}
}
