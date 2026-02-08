using Order.Domain.Repository;

namespace Order.Domain.Service;

/// <summary>
/// บริการจัดการคำสั่งซื้อ (Application Service)
/// เป็นตัวกลางในการสื่อสารระหว่าง UI/API Layer กับ Domain Layer
/// ประสานงานระหว่าง OrderAggregate กับ Repository
/// </summary>
public class OrderService
{
	/// <summary>
	/// Repository สำหรับเข้าถึงและบันทึกข้อมูลคำสั่งซื้อ
	/// </summary>
	private readonly IOrderRepository _orderRepository;

	/// <summary>
	/// สร้าง OrderService ใหม่
	/// </summary>
	/// <param name="orderRepository">Repository สำหรับคำสั่งซื้อ</param>
	public OrderService(IOrderRepository orderRepository)
	{
		_orderRepository = orderRepository;
	}

	/// <summary>
	/// เพิ่มสินค้าเข้าไปในคำสั่งซื้อที่มีอยู่
	/// </summary>
	/// <param name="orderId">หมายเลข ID ของคำสั่งซื้อ</param>
	/// <param name="item">สินค้าที่ต้องการเพิ่ม</param>
	/// <exception cref="InvalidOperationException">
	/// - ถ้าไม่พบคำสั่งซื้อ
	/// - ถ้าคำสั่งซื้อไม่อยู่ในสถานะ Draft
	/// </exception>
	/// <remarks>
	/// ขั้นตอนการทำงาน:
	/// 1. ดึงคำสั่งซื้อจาก Repository
	/// 2. เพิ่มสินค้าลงในคำสั่งซื้อ (โดย OrderAggregate ตรวจสอบ Business Rules)
	/// 3. บันทึกการเปลี่ยนแปลงกลับไปยัง Repository
	/// </remarks>
	/// <example>
	/// var service = new OrderService(repository);
	/// var item = new OrderItem("Mouse", 1, 500);
	/// service.AddItem(orderId, item);
	/// </example>
	public void AddItem(Guid orderId, OrderItem item)
	{
		// ค้นหาคำสั่งซื้อจาก ID
		// ถ้าไม่พบ จะโยน Exception
		var order = _orderRepository.GetById(orderId)
			?? throw new InvalidOperationException("Order not found");

		// เพิ่มสินค้า (OrderAggregate จะตรวจสอบ Business Rules)
		order.AddItem(item);

		// บันทึกการเปลี่ยนแปลงกลับไปยัง Repository
		_orderRepository.Save(order);
	}

	/// <summary>
	/// ยืนยันคำสั่งซื้อ เปลี่ยนสถานะจาก Draft เป็น Confirmed
	/// </summary>
	/// <param name="orderId">หมายเลข ID ของคำสั่งซื้อ</param>
	/// <exception cref="InvalidOperationException">
	/// - ถ้าไม่พบคำสั่งซื้อ
	/// - ถ้าคำสั่งซื้อไม่มีสินค้า
	/// </exception>
	/// <remarks>
	/// ขั้นตอนการทำงาน:
	/// 1. ดึงคำสั่งซื้อจาก Repository
	/// 2. ยืนยันคำสั่งซื้อ (โดย OrderAggregate ตรวจสอบ Business Rules)
	/// 3. บันทึกการเปลี่ยนแปลงกลับไปยัง Repository
	/// </remarks>
	/// <example>
	/// var service = new OrderService(repository);
	/// service.ConfirmOrder(orderId);
	/// </example>
	public void ConfirmOrder(Guid orderId)
	{
		// ค้นหาคำสั่งซื้อจาก ID
		// ถ้าไม่พบ จะโยน Exception
		var order = _orderRepository.GetById(orderId)
			?? throw new InvalidOperationException("Order not found");

		// ยืนยันคำสั่งซื้อ (OrderAggregate จะตรวจสอบว่ามีสินค้า)
		order.Confirm();

		// บันทึกการเปลี่ยนแปลงกลับไปยัง Repository
		_orderRepository.Save(order);
	}

	/// <summary>
	/// ดึงราคารวมทั้งหมดของสินค้าในคำสั่งซื้อ
	/// </summary>
	/// <param name="orderId">หมายเลข ID ของคำสั่งซื้อ</param>
	/// <returns>ราคารวมของสินค้าทั้งหมด</returns>
	/// <exception cref="InvalidOperationException">
	/// ถ้าไม่พบคำสั่งซื้อ
	/// </exception>
	/// <remarks>
	/// สำหรับคำสั่งซื้อที่ไม่มีสินค้า จะคืนค่า 0
	/// </remarks>
	/// <example>
	/// var service = new OrderService(repository);
	/// decimal total = service.GetTotalAmount(orderId);
	/// Console.WriteLine($"ราคารวม: {total} บาท");
	/// </example>
	public decimal GetTotalAmount(Guid orderId)
	{
		// ค้นหาคำสั่งซื้อจาก ID
		// ถ้าไม่พบ จะโยน Exception
		var order = _orderRepository.GetById(orderId)
			?? throw new InvalidOperationException("Order not found");

		// คำนวณและคืนค่าราคารวม
		return order.GetTotalAmount();
	}
}
