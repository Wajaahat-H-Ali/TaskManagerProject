namespace TaskManagerProject.Models
{

    public class TaskItem
    {



        public int? id { get; set; }

        public string title { get; set; } = "";
        public string? description { get; set; }

        public bool Iscomplete { get; set; }

        public DateTime DueDate { get; set; }



    }






}