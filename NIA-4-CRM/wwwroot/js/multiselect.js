let DDLforChosen = document.getElementById("selectedOptions");
let DDLforAvail = document.getElementById("availOptions");
let DDLforChosenNAICS = document.getElementById("selectedNAICSOptions");
let DDLforAvailNAICS = document.getElementById("availNAICSOptions");

/*function to switch list items from one ddl to another
use the sender param for the DDL from which the user is multi-selecting
use the receiver param for the DDL that gets the options*/
function switchOptions(event, senderDDL, receiverDDL) {
    //find all selected option tags - selectedOptions becomes a nodelist 
    let senderID = senderDDL.id;
    let selectedOptions = document.querySelectorAll(`#${senderID} option:checked`);
    event.preventDefault();

    if (selectedOptions.length === 0) {
        alert("Nothing to move.");
    }
    else {
        selectedOptions.forEach(function (o, idx) {
            senderDDL.remove(o.index);
            receiverDDL.appendChild(o);
        });
    }
}
//create closures so that we can access the event & the 2 parameters
let addOptions = (event) => switchOptions(event, DDLforAvail, DDLforChosen);
let removeOptions = (event) => switchOptions(event, DDLforChosen, DDLforAvail);
//assign the closures as the event handlers for each button
document.getElementById("btnLeft").addEventListener("click", addOptions);
document.getElementById("btnRight").addEventListener("click", removeOptions);

// NAICS Handling
let addOptionsNAICS = (event) => switchOptions(event, DDLforAvailNAICS, DDLforChosenNAICS);
let removeOptionsNAICS = (event) => switchOptions(event, DDLforChosenNAICS, DDLforAvailNAICS);
document.getElementById("btnLeftNAICS").addEventListener("click", addOptionsNAICS);
document.getElementById("btnRightNAICS").addEventListener("click", removeOptionsNAICS);

document.getElementById("btnSubmit").addEventListener("click", function () {
    DDLforChosen.childNodes.forEach(opt => opt.selected = "selected");
    DDLforChosenNAICS.childNodes.forEach(opt => opt.selected = "selected");
})