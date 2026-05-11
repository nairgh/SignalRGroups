//create a connection
var cloakSpan = document.getElementById("cloakCounter");
var stoneSpan = document.getElementById("stoneCounter");
var wandSpan = document.getElementById("wandCounter");

var connectionDeathlyHallows = new signalR.HubConnectionBuilder()
            //.configureLogging(signalR.LogLevel.Trace)
    .withUrl("/hubs/deathyhallows").build();

//connect to method that will receive the count of users from the server

connectionDeathlyHallows.on("UpdateDealthyHallowCount", (cloak, stone, wand) => {
   
    cloakSpan.innerText = cloak.toString();
    stoneSpan.innerText = stone.toString(); 
    wandSpan.innerText = wand.toString();

});
//start connection

function fullfilled() {

    connectionDeathlyHallows.invoke("GetRaceStatus").then((raceCounter) => {
        cloakSpan.innerText = cloak.toString();
        stoneSpan.innerText = stone.toString();
        wandSpan.innerText = wand.toString();
    });
    console.log("Connection to UserHub successful");
   
}
function rejected(err) {
    console.log("Connection failed: " + err);
}
connectionDeathlyHallows.start().then(fullfilled, rejected);
