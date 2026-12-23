<%@ Control Language="vb" AutoEventWireup="false" Inherits="BASS.dateCalenderControl" CodeFile="dateCalenderControl.ascx.vb" %>
<script language='javascript' src="..\..\..\js\calender\popcalendar.js"></script>
<SCRIPT LANGUAGE="JavaScript" SRC="..\..\..\js\calender\lw_layers.js"></SCRIPT>
<SCRIPT LANGUAGE="JavaScript" SRC="..\..\..\js\calender\lw_menu.js"></SCRIPT> 
<SCRIPT LANGUAGE="JavaScript" SRC="..\..\..\js\calender\valid.js"></SCRIPT>
<link rel="stylesheet" type="text/css" href="..\..\..\css\styles.css"> 	
<table cellpadding=0 cellspacing=0>
	<tr>
		<td>
	 		<input type=text  name="datevalue" size=10 maxlength=10 value="<%=DateValue%>"  onchange="validedDate('<%=Application("DateFormat")%>');" >
	 					<a onclick='popUpCalendar(this, Form1.datevalue," <%=Application("DateFormat")%>")' href="#"><img border=0 src='..\..\..\images\icon-calendar.gif' title="Select Date For Calendar"></a>
	 		<!--<input type=image src="..\..\..\images\icon-calendar.gif" onclick='popUpCalendar(this, Form1.datevalue," <%=Application("DateFormat")%>")'>-->
		
	 	<!--	<script language='javascript'>
			<!--
			
				if (!document.layers)
					{
			
					//document.write("<input type=button src='..\..\..\images\icon-calendar.gif'  onclick='popUpCalendar(this, Form1.datevalue,\"<%=Application("DateFormat")%>\")' class='normalSmallerBold'>")
					}
					</script>
			-->
			
			
		</td>			
		<td valign =bottom  align =left >
			<p align=left id=dateerr class ="normalTextSmallerColour" ></p>
		</td>
	</tr> 
</table> 