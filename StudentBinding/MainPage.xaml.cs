
using StudentBinding.Models;

namespace StudentBinding
{
    public partial class MainPage : ContentPage
    {
        private Student _displayedStudent;

        public Student DisplayedStudent
        {
            get { return _displayedStudent; }
            set
            {
                if (value != _displayedStudent)
                {
                    _displayedStudent = value;
                    OnPropertyChanged("DisplayedStudent");
                }
            }
        }
      private  Student student1 = new Student();
        private Student student2 = new Student();
        public MainPage()
        {

            InitializeComponent();

          
            student1.name = "Daniel";
            student1.age = 16;
            student1.email = "daniel.minstein@gmail.com";
            student1.birthdate = new DateTime(2010, 03, 19);
            student1.phonenumber = "054-2301989";   
            student1.profile ="daniel.png";
          
            student2.name = "Noa";
            student2.age = 17;
            student2.email = "noa.cohen@gmail.com";
            student2.birthdate = new DateTime(2009,05,20);
            student2.phonenumber = "051-2301909";
            student2.profile = "noa.png";
           
            this.BindingContext = student1;
        }

        private void SwapOnClick(Object sender, EventArgs e)
        {
            String tempname=student1.name;
            int tempage=student1.age;
            String tempphone = student1.phonenumber;
            String tempprofile = student1.profile;
            String tempemail=student1.email;
            DateTime tempbirth=student1.birthdate;
            student1.name = student2.name;
            student1.age=student2.age;
            student1.email=student2.email;  
            student1.birthdate=student2.birthdate;  
                student1.phonenumber=student2.phonenumber;
            student1.profile=student2.profile;
            student2.name = tempname;
            student2.phonenumber=tempphone;
            student2.birthdate=tempbirth;
            student2.email = tempemail;
            student2.profile = tempprofile;
            student2.age=tempage;
        }
        
      
}
}
