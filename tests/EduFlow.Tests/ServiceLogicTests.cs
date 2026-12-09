using EduFlow.Web.Models;
using Xunit;
namespace EduFlow.Tests;
public class ServiceLogicTests
{
 [Theory][InlineData(0,true)][InlineData(50,true)][InlineData(100,true)]
 public void Enrollment_Progress_DefaultRange(int value,bool expected){var e=new Enrollment{StudentId="student",CourseId=1,ProgressPercent=value};var results=new List<System.ComponentModel.DataAnnotations.ValidationResult>();var ok=System.ComponentModel.DataAnnotations.Validator.TryValidateObject(e,new System.ComponentModel.DataAnnotations.ValidationContext(e),results,true);Assert.Equal(expected,ok);}
}