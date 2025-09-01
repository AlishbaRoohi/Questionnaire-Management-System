create database project;

use project;
-- drop database project;

drop table if exists student;
 
drop table if exists answer;
drop table if exists mcqs;
 drop table if exists questionnaire;
 drop table if exists teacher;
 
create table teacher(
id int not null primary key auto_increment,
name char(50),
username varchar(60),
password varchar(60)
);

create table questionnaire(
qid int not null primary key auto_increment,
tid int,
title varchar(60),
description varchar(60),
foreign key(tid) references teacher (id)
);

create table mcqs(
mcq_id int not null primary key auto_increment,
qid int,
qs varchar(100),
optoin_a varchar(100),
optoin_b varchar(100),
optoin_c varchar(100)
);

create table answer(
a_id int not null primary key auto_increment,
mcq_id int,
answer varchar (20),
st_id int ,
 foreign key(mcq_id) references mcqs (mcq_id)
);


create table student(
st_id int not null primary key,
name varchar(20),
roll_number varchar(50)
);

insert into teacher(name,username,password)
values('Ahmed','ahmed','ahmed1'),
('Ali','Ali','Ali1'),
('Adan','Adan','Adan1');



insert into questionnaire(tid,title,description)
values(1,'maths','practice');

select * from questionnaire;

insert into mcqs(qid,qs,option_a,option_b,option_c)
values(1,'what is maths?','language');

