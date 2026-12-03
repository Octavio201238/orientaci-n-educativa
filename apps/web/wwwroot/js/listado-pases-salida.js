function ListadoPases(){
    const self = this;
       const hidNumControl = document.getElementById("hidNumControl");
       this.registros = ko.observableArray([]);

    this.cargarPases = async () => {
         const resp = await fetch("http://localhost:5000/pases-salida/" + hidNumControl.value);
   const formatoFecha = new Intl.DateTimeFormat("es-MX", { year: "numeric", month: "2-digit", day: "2-digit" });
const formatoHora = new Intl.DateTimeFormat("es-MX", { hour: "2-digit", minute: "2-digit", second: "2-digit" });

if (resp.ok) {
    const data = await resp.json();
    console.log("pase ejemplo:", data[0]); 
    const datosprocesados = data.map(x => {
        const d = new Date(x.Fecha);
        const valida = !isNaN(d.getTime());
        return {
            ...x,
            Fecha: valida ? formatoFecha.format(d) : "",
            Hora: valida ? formatoHora.format(d) : ""
        };
    });
    self.registros(datosprocesados);
}
 }

 this.eliminar = async (registro) => {
 if (confirm("¿Desea eliminar el pase de salida con fecha " + registro.Fecha + "?")) {
const resp = await fetch("http://localhost:5000/pases-salida/" + registro.IdRegistro, {
    "method": "DELETE" 
});

if (resp.ok) {
    self.cargarPases();
}
 }
 };
}