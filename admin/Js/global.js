<script language="javascript">
<!--
	var objdoc="document.all.";
	var objcheckT="checked=true";
	var objcheckF="checked=false";
	var objdisT="disabled=true";
	var objdisF="disabled=false";
	var DEL_MSG="Do You want to delete this record?";
	var GROUP_DEL_MSG="All the assigned pages will be deleted. Are you sure want to delete a group?";
	
	
	function cancelme(pageurl)
	{
		
		window.location.href=pageurl;
	  
	}
	function checkalllock()
	{
		var mh = document.getElementById("cbmhlock")
		var sg = document.getElementById("cbsnglock")
		var fixed = document.getElementById("cbfixedCheckbox2")
		
		if (mh.checked==false && sg.checked==false && fixed.checked==false)
			{
				alert("Please Select atleast one Lock");
				return false;
			}
	}
	function gotourl(pageurl)
	{
		
		location.href=pageurl;
	  
	}
	function getconfirm()
	{
		if (confirm(DEL_MSG)==true)
			return true;
		else 
			return false;
	}	
	
	function getconfirmDel()
	{
		if (confirm(GROUP_DEL_MSG)==true)
			return true;
		else 
			return false;
	}	
	
	function getEmail()
	{
		var inp = document.getElementById("hdnEmailId")
		var val = prompt('Enter Email Id','');
		inp.value = val;
		if (val != null && val != '' && val!='null')
			{return true;}
		else {return false;	}
	}	
	
	function viewatm(id)
		{
				 window.open("../atm/atminfo.aspx?id="+ id,'','top=175,left=170,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=no,resizable=no,copyhistory=1,width=750,height=410;')
				
		}
	
	function view(id)
		{
			var inp = document.getElementById(id)
			if (inp.value =='0')
				{
				alert('Please Select Atm Id')
				}
			else
				window.open("../atm/atminfo.aspx?id="+ inp.value,'','top=170,left=145,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=no,resizable=no,copyhistory=1,width=750,height=410;')
				
		}
	
	
	function getrunno()
	{
		var run 
		var md =  new Date()
		var vno = document.all("ddlshift");
		var shiftno = vno.options[vno.selectedIndex].value;
		run = document.getElementById("txtrunno");
		run.value = document.all.ddlday.value + '/' +  document.all.ddlroute.value  + '/' + addzero(shiftno) ;
	}	
	function getdrrunno()
	{
		var run 
		var md =  new Date()
		var vno = document.all("ddlshift");
		var shiftno = vno.options[vno.selectedIndex].value;
		run = document.getElementById("txtrunno");
		run.value = '8/' + document.all.ddlday.value  + '/' + addzero(shiftno) ;
	}
	function addzero(run)
	{
	if  (run <=9)
		{
		return '0' + run
		}
		else
		{
		return  run
		}
	}	
		
		function disableListItems(checkBoxListId, checkBoxIndex, numOfItems)
			{
			objCtrl = document.getElementById(checkBoxListId); // Get the checkboxlist object.
			if(objCtrl == null) 	 // Does the checkboxlist not exist?
			{
				return;
			}
			var i = 0;
			var objItem = null;
			var objItemChecked = 
			document.getElementById(checkBoxListId + '_' + checkBoxIndex);     // Get the checkbox to verify.
			if(objItemChecked == null)     // Does the individual checkbox exist?
			{
				return;
			}
			var isChecked = objItemChecked.checked;     // Is the checkbox to verify checked?
			for(i = 0; i < numOfItems; i++) // Loop through the checkboxes in the list.
			{
				objItem = document.getElementById(checkBoxListId + '_' + i);
				if(objItem == null)
				{
					continue;
				}
				// If i does not equal the checkbox that is never to be disabled.
				if(i != checkBoxIndex)
				{
					objItem.disabled = isChecked;             // Disable/Enable the checkbox.
					if(isChecked) // Should the checkbox be disabled?
					{
						objItem.checked = false; // Uncheck the checkbox.
					}
				}
				}
			}
	function viewroutesheet()
		{
		
			return window.open("routesheetprint.aspx",'','top=200,left=175,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=no,resizable=no,copyhistory=1,width=800,height=400;')
			return true;
		}
	
	
	function viewemp()
		{
			
			return window.open("employees.aspx",'','top=200,left=300,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=350,height=175;')
			return true;
		}

function enableroute(checkname) 
	{
		var frm = document.forms[0];
		if (howMany(checkname) > 1)
			{
			document.getElementById('divroute').disabled = true
			document.getElementById('cbroute').disabled = true
			}
		else
			{
			document.getElementById('divroute').disabled =  false
			document.getElementById('cbroute').disabled = false
			}
	}	

function howMany(checkboxname)
	{
		var conlength = checkboxname.length;
		var frm = document.forms[0];
		var vCount = 0;
		for (i=0; i<frm.length; i++) 
			{
			if (frm.elements[i].name.substring(0,conlength) == checkboxname)
				{
					if(frm.elements[i].checked == true) 
						{
							vCount++;
						}
				} 
			}
		return vCount;
	}
	
	function CountCB(checkboxname)
	{
		var frm = document.forms[0];
		var vCount = 0;
		for (i=0; i<frm.length; i++){
			if (frm.elements[i].name.indexOf(checkboxname) != -1){
					if(frm.elements[i].checked == true) {
							vCount++;
						}
				} 
			}
		return vCount;
	}
	
	function CheckATM(checkname,errmsg)
	{
		if (CountCB(checkname) == 0){
			alert(errmsg);
			return false;
		}
		else {
		
		return true;
		}
	}
	function CheckCBLATM(checkname,msg)
	{
		if(document.getElementById(checkname))
		{	
			if (CountCB(checkname) == 0)
			{
				alert(msg)
				return false;
			}
			else 
			{
				return true;
			}
		}
		else {
				return true;
		}
	}
	
	function CheckRights(checkname)
	{
		alert(checkname)
		alert(CountCB(checkname))
		if (CountCB(checkname) == 0){
			alert("Please select atleast one Rights");
			return false;
		}
		else {
		
		return true;
		}
	}
	function CheckDay(checkname)
	{
		if (CountCB(checkname) == 0){
			alert("Please select atleast one Day");
			return false;
		}
		else {
		
		return true;
		}
	}

function CheckB(checkname,errmsg)
{
	if (CheckATM(checkname,errmsg)==true)
		{return true;}
	else{
	
	return false;}
	
	
	//return CheckATM(checkname)
}

function CheckD(checkname)
{
	if (CheckDay(checkname)==true)
		{return true;}
	else{
	
	return false;}
	
	
	//return CheckATM(checkname)
}
function GetFoc(myurl)
		{
		
		var code=document.getElementById(myurl).focus();
		}
		//-->
		
function GetUrl(desgurl)

		{
		<%
			
			'str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
			'str1 = str.Substring(3)
		%>
		var tempurl = "&t=t";
		var desturl=(desgurl+document.URLUnencoded)+tempurl;
		
		location.href = desturl;
		}

function clear_value()
        {
			obj = window.event.srcElement;
			obj.setAttribute("persistValue","");
        }

 function givealert()
 {
	alert('Hi Prem');
 } 
 
 function SelectAll(chkVal, idVal,conName) 
			{
				var conlength = conName.length;
				var frm = document.forms[0];
				if (idVal.indexOf('conName') != -1 && chkVal == true)
					  alert(5);
						for (i=0; i<frm.length; i++) {
								if (idVal.indexOf (idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {
										if(chkVal == true) {
											frm.elements[i].checked = true; 
										 } 
										else  {
											frm.elements[i].checked = false; 
										}
									 } 
							} 
	   	   	} 
	
	
function KeySortDropDownList_onkeypress (dropdownlist,caseSensitive) {
	// check the keypressBuffer attribute is defined on the dropdownlist
	var undefined; 
	if (dropdownlist.keypressBuffer == undefined) { 
		dropdownlist.keypressBuffer = ''; 
	} 
	// get the key that was pressed 
	var key = String.fromCharCode(window.event.keyCode); 
	dropdownlist.keypressBuffer += key;
	if (!caseSensitive) {
		// convert buffer to lowercase
		dropdownlist.keypressBuffer = dropdownlist.keypressBuffer.toLowerCase();
	}
	// find if it is the start of any of the options 
	var optionsLength = dropdownlist.options.length; 
	for (var n=0; n < optionsLength; n++) { 
		var optionText = dropdownlist.options[n].text; 
		if (!caseSensitive) {
		optionText = optionText.toLowerCase();
		}
		if (optionText.indexOf(dropdownlist.keypressBuffer,0) == 0) { 
		dropdownlist.selectedIndex = n; 
		return false; // cancel the default behavior since 
						// we have selected our own value 
		} 
	} 
	// reset initial key to be inline with default behavior 
	dropdownlist.keypressBuffer = key; 
	return true; // give default behavior 
	} 
	
	/**********************Textarea Validation : Max Length*******************************/	
	function textareaValidation(aName,aLength){	
		a=""
		aTval=""
		tName=eval("document.all."+ aName +".value")
				if (tName.length > parseInt(aLength))
				{
					alert("You have exceeded Maxlength")
					//alert(tName)
					for (i=0; i < aLength; i++ ){
						//aTval=tName.substr(0,(aLength))
						//alert(tName.charCodeAt(i))
						if (tName.charCodeAt(i) == 13 || tName.charCodeAt(i) == 10 ||tName.charCodeAt(i) == 39){						
							a=" "
						}
						else{
						//alert("Ok")						
							a=tName.charAt(i)
						}						
						aTval=aTval+a
					//	alert(aTval)
					}
					//alert(aTval)			
					eval("document.all."+ aName +".value='"+ aTval +"'")					
				}										
	}
/*********************END**********************/

/*******************txtdateValidation***************/
	function getdateValidation(objName,aMsg){
		var myDate=new Date()												//System Date
		var mytxtDate=new Date()											//System date Object	
		//var aDate=myDate.getDate()+"/"+ (myDate.getMonth()+1) +"/"+ myDate.getFullYear()
		//alert(aDate)		
		var txtDate=eval("document.all."+objName+".value")  				//Form textbox Value Date
		var txtValue=txtDate.split('/')											
		mytxtDate.setFullYear(txtValue[2],(txtValue[1]-1),txtValue[0])		//Defing date to setFullYear function 
		//alert(myDate + ">" + mytxtDate)
			if (myDate > mytxtDate)
			{
				alert(aMsg + "Date should not be less then current date");
				eval("document.all."+objName+".focus();");
				return false;
			}				
		return true;
	}
	
	function gettimeval(objtime){
	var stringArray = new Array();
	stringArray = objtime.split(':');
	var hrs = stringArray[0]
	var min = stringArray[1]
	var totalmin = Math.abs(hrs)*60 + Math.abs(min)
	return totalmin
	}
	
	
	
	function gettimevalidate(starttime,endtime,at){
		if (gettimeval(at) >= gettimeval(starttime) && gettimeval(at) <=gettimeval(endtime))
		{	
			return true;
		}
		else
		{	
			alert("Arrival Timed should  be between " + starttime + " and " + endtime);
			return false;
		}
	}
	
	function gettime(){
		starttime = document.all.txtstarttime.value;
		endtime = document.all.txtstoptime.value;
		var st = gettimeval(starttime)
		var et = gettimeval(endtime)
			
		if ((st) > (et))
		{
			alert("Start Time should  be less then Stop time");
			document.all.txtstoptime.focus()
			return false;
		}		
	return true;
	}
	function CheckTimeBetween(st,et,errmsg){
		var st = gettimeval(st)
		var et = gettimeval(et)
					
		if ((st) >= (et))
		{
			alert(errmsg);
			return false;
		}		
	return true;
	}	
	
	function TimeValidate(starttime,endtime,at){
			newat = CheckNo(at.value);
			if ( gettimeval(newat) > gettimeval(starttime) || gettimeval(newat) < gettimeval(endtime))
			{
				
				alert("Arrival Time should  be  between " + starttime + " and " + endtime);
				return true;
			}	
			return true;
	}
	function TimeValidateRun(at,errmsg){
	        starttime = document.getElementById("ctl00_CPH2_txtstarttime").innerHTML
			endtime = document.getElementById("ctl00_CPH2_txtstoptime").innerHTML
															
			newat = CheckNo(at);
			arivaltime = gettimeval(newat);
			st = gettimeval(starttime);
			et = gettimeval(endtime);
		
			
			if ( arivaltime < st || arivaltime > et )
			{
				
				alert(errmsg + " Time should  be  between " + starttime + " and " + endtime);
				return false;
			}	
			return true;
	}
	function KmValidateRun(km,errmsg){
	         		
			inkm = document.getElementById("ctl00_CPH2_lblstartkm").innerHTML
			outkm = document.getElementById("ctl00_CPH2_lblstopkm").innerHTML
		
			if ((parseInt(km) < parseInt(inkm)) || (parseInt(km) > parseInt(outkm)))
			{
				alert(errmsg + " should  be  between " + inkm + " and " + outkm);
				return false;
			}	
			return true;
	}
	
	function CheckNo(no)
	{
	if (no == "")
		{return 0}
		else
		{return no}
	}
	function TestString(S) {
		return /^([01]?[0-9]|[2][0-3])(:)([0-5][0-9])?$/.test(S)
		}

	function TestTime(at) {
	if (TestString(at.value)==false) {
		alert("Please Enter Proper Time")
		at.focus()
		return false;
		}		
	return true;
	}
	function CheckTime(at,errmsg) {
	arrive = document.getElementById(at)
	if (TestString(arrive.value)==false) {
		arrive.focus()
		alert(errmsg)
		return false;
		}		
	return true;
	}
	

function getrunatm(p)
{
	var r3 = p.getElementsByTagName("table")[2];
	if (r3.rows.length == 1)
		{				
		alert("Please add atleast one Atm to daily run !");
		return false;
		}
	return true;
	}
	
</script>
