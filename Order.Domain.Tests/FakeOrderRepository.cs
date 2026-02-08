using Order.Domain.Repository;
using Order.Domain.Service;

namespace Order.Domain.Tests;

/// <summary>
/// Repository Mock สำหรับการทดสอบ
/// ใช้ Dictionary เก็บข้อมูลคำสั่งซื้อ In-Memory แทนการใช้ Database จริง
/// สำหรับ Unit Testing เท่านั้น ไม่ควรใช้ในโปรแกรมจริง
/// </summary>
public class FakeOrderRepository : IOrderRepository
{
	/// <summary>
	/// ที่เก็บข้อมูลคำสั่งซื้อ (Key: ID, Value: OrderAggregate)
	/// </summary>
	private readonly Dictionary<Guid, OrderAggregate> _store = new();

	/// <summary>
	/// ค้นหาคำสั่งซื้อจาก ID
	/// </summary>
	/// <param name="orderId">หมายเลข ID ของคำสั่งซื้อ</param>
	/// <returns>
	/// OrderAggregate ถ้าพบ
	/// null ถ้าไม่พบ
	/// </returns>
	public OrderAggregate? GetById(Guid orderId)
		=> _store.TryGetValue(orderId, out var order) ? order : null;

	/// <summary>
	/// บันทึกหรืออัปเดตคำสั่งซื้อ
	/// </summary>
	/// <param name="order">คำสั่งซื้อที่ต้องการบันทึก</param>
	/// <remarks>
	/// ใช้ Dictionary Indexer เพื่อ insert หรือ update
	/// ถ้า Key มีอยู่แล้ว จะทำการอัปเดต
	/// ถ้าเป็น Key ใหม่ จะเพิ่มใหม่
	/// </remarks>
	public void Save(OrderAggregate order)
		=> _store[order.Id] = order;

	/// <summary>
	/// เพิ่มข้อมูลเริ่มต้นลงใน Repository
	/// ใช้สำหรับการตั้งค่า Test Case ก่อนการทดสอบ
	/// </summary>
	/// <param name="order">คำสั่งซื้อที่ต้องการเพิ่ม</param>
	/// <remarks>
	/// เป็น Helper Method สำหรับการทดสอบเท่านั้น
	/// ไม่ได้กำหนดไว้ใน IOrderRepository Interface
	/// </remarks>
	public void Seed(OrderAggregate order)
		=> _store[order.Id] = order;
}