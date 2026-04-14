namespace CollocAsp.Models
{
	public class Subject
	{
	

		public string Name { get; set; }
		public string Type { get; set; }
		public int Time { get; set; }
		public Guid Id { get; set; }

		public Subject(string name, string type, int time = 2)
		{
			Name = name;
			Type = type;
			Time = time;
			Id = Guid.NewGuid();
		}
	}
}
