create database loja_calcados;
use loja_calcados;

create table produtos (
id int primary key,
modelo varchar(100) not null,
marca varchar(50) not null,
categoria varchar(50) not null,
numeracao varchar(10) not null,
preco decimal(10,2) not null,
estoque int default 0
);

select * from produtos;