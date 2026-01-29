-- postgresql

create table a
(
    id serial primary key,
    name varchar(20) not null unique
);