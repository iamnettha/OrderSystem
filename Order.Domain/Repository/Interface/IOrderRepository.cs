using Order.Domain.Service;

namespace Order.Domain.Repository;

/// <summary>
/// Interface ที่กำหนดสัญญา (Contract) สำหรับการเข้าถึงข้อมูลคำสั่งซื้อ
/// เป็นส่วนของ Repository Pattern ในการแยกตรรกะการเข้าถึงข้อมูลจาก Business Logic
/// </summary>
public interface IOrderRepository
{
	/// <summary>
	/// ค้นหาคำสั่งซื้อจากหมายเลขเอกลักษณ์ (ID)
	/// </summary>
	/// <param name="orderId">หมายเลข ID ของคำสั่งซื้อที่ต้องการค้นหา</param>
	/// <returns>
	/// OrderAggregate ถ้าพบคำสั่งซื้อ
	/// null ถ้าไม่พบคำสั่งซื้อ
	/// </returns>
	/// <example>
	/// var order = repository.GetById(orderId);
	/// if (order != null)
	/// {
	///     // ทำการประมวลผล
	/// }
	/// </example>
	OrderAggregate? GetById(Guid orderId);

	/// <summary>
	/// บันทึกหรืออัปเดตคำสั่งซื้อลงในที่เก็บข้อมูล
	/// </summary>
	/// <param name="order">คำสั่งซื้อที่ต้องการบันทึก</param>
	/// <remarks>
	/// ถ้าคำสั่งซื้อมี ID ที่มีอยู่แล้ว จะทำการอัปเดต
	/// ถ้าเป็นคำสั่งซื้อใหม่ จะเพิ่มใหม่
	/// </remarks>
	void Save(OrderAggregate order);
}