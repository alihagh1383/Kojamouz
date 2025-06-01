using System;
using System.Collections.Generic;
using System.Text;

namespace Mono.Share.Types
{
    [Flags] public enum DayOfWeek { Saturday = 0b1, Sunday = 0b10, Monday = 0b100, Tuesday = 0b1000, Wednesday = 0b10000, Thursday = 0b100000, Friday = 0b1000000 }
    [Flags] public enum Level { Beginner = 0b1, Intermediate = 0b10, Advanced = 0b100 }
    [Flags] public enum DayTimes { Morning = 0b1, Noon = 0b10, Night = 0b100 }
    [Flags] public enum Equipment { Laptop = 0b1, Software = 0b10, Accessories = 0b100 }
    [Flags] public enum CourseType { InPerson = 0b1, Intensive = 0b10, PrivateCourse = 0b100, SemiPrivateCourse = 0b1000 }
    [Flags] public enum CertificateType { Domestic = 0b00001, TechnicalProfessional = 0b00010, International = 0b00100, }
    [Flags] public enum Discount { Cash = 0b1, Installment = 0b10, Checks = 0b100, Free = 0b1000 }
    public enum LocationType { Continent = 0b1, Country = 0b10, State = 0b100, Province = 0b1000, City = 0b10000, Region = 0b100000, Subregion = 0b1000000 }
}
