using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace UniversityManagement.Models
{
    public class StudentSearchViewModel
    {
        // Search criteria
        [Display(Name = "Student Name")]
        public string NameSearch { get; set; }

        [Display(Name = "Address Contains")]
        public string AddressSearch { get; set; }

        [Display(Name = "Campus")]
        public int? SelectedCampusId { get; set; }

        // Dropdown list data
        public SelectList CampusList { get; set; }

        // Search results
        public List<Student> Students { get; set; }
    }
}