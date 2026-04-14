using CollocAsp.Models;

namespace CollocAsp.Data
{
	public class SubjectRepositopy
	{
		public List<Subject> subs = new List<Subject>
		{
			new Subject("Русский", "очно",6),
			new Subject("математика", "очно", 8),
			new Subject("Алгебра", "очно",8 )
		};
		public List<Subject > GetAll()
		{
			return subs;
		}

		public Subject? TryGetById(Guid id)
		{
			return subs.FirstOrDefault(sub => sub.Id == id);
		}
	}
}
