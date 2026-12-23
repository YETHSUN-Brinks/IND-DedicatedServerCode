
var MSG=" Please enter Date"
var DDMM_MSG=" Please enter date in DD/MM/YYYY format"
var MMDD_MSG=" Please enter date in MM/DD/YYYY format"

var DayMSG	= " Please enter correct Date"
var MonthMSG = " Please enter correct month"
var YearMSG = " Please enter correct year"

function validedDate(format)
{
	var code = document.getElementById('datevalue')
	var sDate = code.value;	
	if (sDate == "")
		{
		 if (format = "dd/mm/yyyy")
			{
			 MSG = DDMM_MSG; 
	    	}
		 else if (format = "mm/dd/yyyy")
			{
			 msg=MMDD_MSG; 
		    }			
		clearErr();	
		dateerr.innerText=MSG;
		return false;
		}	
	var status=0;	
    var iDay, iMonth, iYear;
    var arrValues;
    var today = new Date();
    
    arrValues = sDate.split("/");
    
    if (format == "dd/mm/yyyy")
		{
		iDay = arrValues[0];
		iMonth = arrValues[1];
		iYear = arrValues[2];
		MSG=DDMM_MSG;
		}
		
	else if (format == "mm/dd/yyyy")
		{
		iMonth = arrValues[0];
		iDay = arrValues[1];
		iYear = arrValues[2];	
		}
		
		if (dayCheck (iDay) == false)	
		{	
		  return false;
		}	
		
		
		if (monthCheck(iMonth) == false)
		{
	  		return false;		
	  	}
	  	
	  	if (yearCheck(iYear) == false)
	  	{
			return false;
		}
		
		return DateCheck(iDay,iMonth,iYear); 
}

 function dayCheck(Cday)
	{
		if((Cday > 31))
		  {
			dateerr.innerText=DayMSG ;
			return false;			
		  }
		return true;
	}	
	
 function monthCheck(Cmonth)
	{
		if( (Cmonth == null) || (Cmonth > 12))
			{
			 dateerr.innerText=MonthMSG ;
			 return false;			
			}
		return true;
	}
	
function yearCheck(Cyear)
	{
		if((Cyear == null) || (Cyear < 1900 || Cyear > today.getFullYear()) )
		{
			dateerr.innerText=YearMSG;
			return false;			
		}		
		return true;
	}
	
	function DateCheck(CDay ,CMonth,CYear)
	{
  	 var dummyDate = new Date(CYear, CMonth - 1, CDay);
     if ((dummyDate.getDate() != CDay) ) 
		{
		 dateerr.innerText=DayMSG ;
		  return false;
        }
      if ((dummyDate.getMonth() != CMonth - 1))
       {
		 dateerr.innerText=MonthMSG;
		  return false;
        }
      if ((dummyDate.getFullYear() != CYear))
		{
		 dateerr.innerText=YearMSG;
		  return false;
        }  
       clearErr();	     
       return true;            
	}	
	
function clearErr()
{
	dateerr.innerText=""
}
