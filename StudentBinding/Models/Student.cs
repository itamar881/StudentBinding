using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentBinding.Models
{
    public class Student:ObservableObject
    {
        private string _name;

        public string name
        {
            get { return _name; }
            set
            {
                if (value != _name)
                {

                    _name = value;
                    OnPropertyChanged("name");
                }
            }
        }
        private String _profile;
        public String profile
        {
            get { return _profile; }
            set
            {
                if (value != _profile)
                {
                    _profile = value;
                    OnPropertyChanged("profile");
                }
            }
        }

        private int _age;
        public int age
        {
            get { return _age; }
            set
            {
                if (value != _age)
                {
                    _age = value;
                    OnPropertyChanged("age");
                }
            }
        }

        private DateTime _birthdate;
        public DateTime birthdate
        {
            get { return _birthdate; }
            set
            {
                if (value != _birthdate)
                {
                    _birthdate = value;
                    OnPropertyChanged("birthdate");
                }
            }
        }
        private String _email;
        public String email
        {
            get { return _email; }
            set
            {
                if (value != _email)
                {
                    _email = value;
                    OnPropertyChanged("email");
                }
            }
        }
        private String _phonenumber;
        public String phonenumber
        {
            get { return _phonenumber; }
            set
            {
                if (value != _phonenumber)
                {
                    _phonenumber = value;
                    OnPropertyChanged("phonenumber");
                }
            }
        }

    }
}
