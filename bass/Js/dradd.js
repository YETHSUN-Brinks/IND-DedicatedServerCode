

function cancelme(pageurl){		
		window.location.href=pageurl;	  
	}

function Massage(a,msg){
	if (!a){
		alert("Please Select " + msg);
		return false;
	}
	return true;
}

function checksubmit(){
alert(1);
	
//		if (document.all.ctl00_CPH2_rdalltype_0.checked == true){		
//		//Validation For Branch Wise Branch			
//			var checkbox_choice = false;	
//			for(i=0; i<document.all.ctl00_CPH2_countbranch.value; i++){				
//				if(eval("document.all.ctl00_CPH2_ckbranch_"+i+".checked")){
//					checkbox_choice =true;
//				}
//			}
//			if(Massage(checkbox_choice," Branch")==false){
//				return false;
//			}					
//		//Validation For Branch Wise Shift
//			var checkbox_choice = false;	
//			for(i=0; i<document.all.ctl00_CPH2_countbranchshift.value; i++){				
//				if(eval("document.all.ctl00_CPH2_branchshift_"+i+".checked")){					
//					checkbox_choice =true;
//				}
//			}	
//			if(Massage(checkbox_choice," Shift")==false){
//					return false;
//				}								
//			return true;
//		}
//		
//		if (document.all.ctl00_CPH2_rdalltype_1.checked == true){		
//		//alert("ok")		
//		//return false;
//			var radio_choice = false;					
//			for(i=0;i<document.all.ctl00_CPH2_routebranch.length-1;i++){
//				if(eval("document.all.ctl00_CPH2_routebranch_"+i+".checked"))					
//				radio_choice =true;
//			}						
//			if(Massage(radio_choice," Branch")==false){
//				return false;
//			}													
//			var radio_choice = false;
//			for(i=0;i<document.all.ctl00_CPH2_shifts.length-1;i++){
//				if(eval("document.all.ctl00_CPH2_shifts_"+i+".checked"))					
//				radio_choice =true;
//			}						
//			if(Massage(radio_choice0," Shift")==false){
//				return false;
//			}									
//			var checkbox_choice = false;
//			for(i=0;i<document.all.ctl00_CPH2_countrouter.value;i++){
//				if(eval("document.all.ctl00_CPH2_ckroutno_"+i+".checked"))							
//					checkbox_choice =true;
//			}
//			if(Massage(checkbox_choice," Route No")==false){
//				return false;
//			}					
//			return true;
//		}
//	//}//First End
//	
//		if (document.all.ctl00_CPH2_rdalltype_2.checked == true){				
//			var radio_choice = false;					
//			for(i=0;i<document.all.ctl00_CPH2_atmbranch.length-1;i++){
//				if(eval("document.all.ctl00_CPH2_atmbranch_"+i+".checked"))					
//				radio_choice =true;
//			}						
//			if(Massage(radio_choice,"ATM Wise Branch")==false){
//				return false;
//			}													
//			var radio_choice = false;
//			for(i=0;i<document.all.ctl00_CPH2_atmshift.length-1;i++){
//				if(eval("document.all.ctl00_CPH2_atmshift_"+i+".checked"))					
//				radio_choice =true;
//			}						
//			if(Massage(radio_choice,"ATM Wise Shift")==false){
//				return false;
//			}									
//			var checkbox_choice = false;
//			for(i=0;i<document.all.ctl00_CPH2_counteratm.value;i++){
//				if(eval("document.all.ctl00_CPH2_atmrouteno_"+i+".checked"))							
//					checkbox_choice =true;
//			}
//			if(Massage(checkbox_choice,"ATM Wise Route No")==false){
//				return false;
//			}	
//				
//			return true;
//		}
}
	