using Models;

namespace ClassService.Repositories;

public interface IClassBookingRepository
{
    Task<ClassBooking?> GetById(int id);
    Task<List<ClassBooking>> GetAll();
    Task<ClassBooking> Create(ClassBooking classBooking);
    Task<ClassBooking?> Update(int id, ClassBooking classBooking);
    Task<ClassBooking?> Delete(int id);
    Task DeleteByClassId(int classId);
}