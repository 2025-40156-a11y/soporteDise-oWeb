<?php

$host = "localhost";
$usuario = "root";
$contra = "";
$nombrebd = "auto";

$conexion = mysqli_connect($host, $usuario, $contra, $nombrebd);
if (!$conexion) {
    echo "error al conectar por mysql";
}
?>