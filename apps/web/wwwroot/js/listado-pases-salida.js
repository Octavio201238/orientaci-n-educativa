function ListadoPases(){
    const self = this;
    const hidNumControl = document.getElementById("hidNumControl");

    this.registros = ko.observableArray();

    this.cargarPases = async () => {
const resp = await fetch("http://localhost:5000/pases-salida/" + hidNumControl.value);
if(resp.ok){
    const datos = await resp.json();
    self.registros(datos);
 }
 };
}