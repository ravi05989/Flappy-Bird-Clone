**Unix Operating System and Shell Programming** 

© Amity University Press **All Rights Reserved** No parts of this publication may be reproduced, stored in a retrieval system or transmitted in any form or by any means, electronic, mechanical, photocopying, recording or otherwise without the prior permission of the publisher. **Advisory Committee** _Chairman_ : Ms. Monica Agarwal _Members_ : Prof. Arun Bisaria Dr. Priya Mary Mathew Prof. Aindril De Mr. Alok Awtans Dr. Coral J Barboza Dr. Monica Rose Mr. Sachit Paliwal **Subject Matter Experts** Ms. Nisha Ahuja Published by Amity University Press for exclusive use of Amity Directorate of Distance and Online Education, Amity University, Noida-201313 

**<mark>Contents</mark> Page No. Module -1: Introduction to Unix 01** 1.1 Introductory Concept to OS 1.1.1 Introduction to OS 1.1.2 History of Unix 1.1.3 UNIX Family 1.1.4 Unix System Layered  Architecture 1.2 Unix File System 1.2.1 Unix File System 1.2.2 Unix Paths 1.2.3 UNIX File System Structure 1.2.4 Inode 1.3 Process 1.3.1 Basic Concept of Process 1.3.2 Process State Diagram 1.3.3 Type of Shells 1.3.4  Introduction of Basic System Calls **Module -2: Unix Commands 59** 2.1 Work on Unix Terminal 2.1.1 Telnet Connect through Login Account, Password, Logout 2.1.2 Internal and External Commands 2.1.3 Shell, Current Working Directory, Referring to Home Directories 2.2 Unix File Handling 2.2.1 Commands to Move Around by Path Concept, Creating New Directories 2.2.2 Creating Files – touch, cat 2.2.3 Copying Files; Moving Files, Deleting Files and Directories 2.2.4 View File - cat, more, pg, less 2.2.5 head , tail, Cal, banner 2.2.6 file, wc, sort, cut 2.2.7 grep, cmp, comm., diff 2.2.8 expr, bc, exit 2.2.9 Getting Online Help; Manual Pages 2.2.10 Meta Characters, Wildcards 2.2.11 Listing Files, Hidden Files 2.3 Standard Input/Output 

2.3.1 Introduction to Redirection 2.3.2 Redirecting Input 2.3.3 Redirecting Output and Error 2.4 Unix Permissions 2.4.1 Concept of User and Group Permissions and Its Dependencies 2.4.2 Changing, Setting Permissions 2.4.3 Changing Permissions 2.5 Unix Links 2.5.1 File Links 2.5.2 Types of Links 2.5.3 ln Command 2.6 Process Management in Unix 2.6.1 Concept of Jobs and Process 2.6.2 Process ID; Foreground and Background Jobs 2.6.3 Suspend and Interrupt a Process 2.6.4 Killing Jobs 2.6.5 Changing Password, Exit **Module - 3: VI Editor 154** 3.1 Vi Editor 3.1.1 Command Mode, Insert Mode and Last Line Mode 3.1.2  Commands to Change Word, Change Line 3.1.3 Command to Delete Character, Insert Line, Delete Text 3.1.4 Commands to Delete Current Line, Delete n Lines, Delete Remainder of Lines 3.1.5 Command for Copying and Moving; Saving and Exiting 3.1.6 Command for Moving the Cursor; including Other Files 3.2 Shell Scripting 3.2.1 Introduction to Shell Scripting, Concept of Vi Help 3.2.2 Running Shell Commands; Search and Replace Commands; Commands for Changing and Deleting Text 3.2.3 A Sample Code Snippet of a Shell Script **Module -4: Shell Programming 181** 4.1 Introduction to Shell 4.1.1 Shell as an Interpreter, Keywords 4.1.2 Shell Variables, Environment Variables and Keywords 4.1.3 Shell Script and Execution Methods 4.2 Basics of Shell Programming 4.2.1 Redirection, Pipes 

|4.2.2  Pattern Matching, Command Substitution<br>|
|---|
|4.2.3 Setting Positional Parameters (Set Command), Shift<br>|



|4.2.4 Assignment Statements, Arithmetic, Logcal and Relational Operators, Read, Echo<br>|
|---|
|4.2.5 Shift, Meta characters<br>|



- 4.3 Shell Scripting 4.3.1 Test Command: Numerical Test, File Test and String Test 

|4.3.2 for Loop<br>|
|---|
|4.3.3 while and until Loop<br>|



4.3.2 for Loop 4.3.3 while and until Loop 4.3.4 case and switch **Module -5: System Administration** 5.1 System Administration 5.1.1 Adding and Removing Users, Changing Password 5.1.2 Disk Management, Starting and Shutting Down the System 5.1.3 File System Mounting and Unmounting 5.1.4 Monitoring System Usage 5.1.5 Ensuring System Security 

**233** 

**Unix Operating System and Shell Programming** 

1 

**Module - I: Introduction to Unix Notes Learning Objectives: At the end of this module, you will be able to understand:** ● Introduction to OS ● History of Unix ● UNIX Family ● Unix System Layered Architecture ● Unix File System ● Unix Paths ● UNIX File System Structure ● Inode ● Basic Concept of Process ● Process State Diagram ● Type of Shells ● Introduction of Basic System Calls **Introduction** An operating system is a piece of software that controls how computers work. The hardware must include necessary measures to ensure the computer system’s correct functioning and to prevent user programmes from interfering with the system’s proper operation. To run other applications, every computer must have an operating system. The operating system manages how the hardware is used by the many system and application applications for different users. It just creates a setting in which other applications can perform beneficial tasks. The operating system is a collection of applications that run on a computer and allow it to function effectively. It does things like recognise keyboard input, maintain track of files and folders on the hard drive, deliver output to the display screen, and operate peripheral devices. The UNIX file system allows you to organise and manage your data in a robust and flexible way. In this unit we discuss the most significant commands for managing files and directories and present the basic notions of the file system. The commands that perform basic file manipulation activities, such as reading files, changing directories, deleting, and moving files, are among the most commonly used UNIX commands. **Types of Processes** There are fundamentally two types of processes in Linux: Foreground processes (also referred to as interactive processes): A terminal 

Amity Directorate of Distance & Online Education 

2 

|**Unix Operating System and Shell Programming**<br>session is used to set up and control these devices. To put it another way, such<br>operations must be initiated by a user who is connected to the system; they do not<br>begin automatically as part of the system’s functions or services.<br>Background processes (also referred to as non-interactive/automatic processes):<br>Background processes are those that do not require human input and are not<br>connected to a terminal.<br>**1.1 Introductory Concept to OS**<br>An operating system serves as a bridge between the computer’s user and its<br>hardware. The goal of an operating system is to offer a convenient and efficient<br>environment in which a user may run programmes.<br>Online|
|---|
|**1.1.1 Introduction to OS**<br>An operating system (OS) is a set of applications that serves as a conduit between<br>a computer’s user and its hardware. An operating system’s objective is to offer an<br>environment in which a user may run programmes. Operating systems are thought<br>of as resource supervisors. Computer hardware, which includes processors, storage,<br>input/output devices, communication devices, and data, is the most important resource.<br>Implementing the user interface, sharing hardware between users, allowing users<br>to share data among themselves, preventing users from interfering with one another,<br>scheduling resources among users, facilitating input/output, recovering from errors,<br>accounting for resource usage, facilitating parallel operations, organising data for<br>secure and rapid access, and handling network communications are just a few of the<br>operating system’s functions.<br>There are four essential components of a computer system: hardware, operating<br>system, application software, and users. The hardware in a computer system provides<br>the basic computational resources. The application programmes specify how these<br>resources are to be employed to solve the users’ computing problems. The operating<br>system manages and coordinates the utilisation of hardware by the many system and<br>application applications for different users.<br>An operating system can be thought of as a resource allocator. CPU time, memory<br>space, file storage space, input/output devices, and other resources (hardware and<br>software) may be required to solve an issue on a computer system. The operating<br>t fti     llti  t ti<br>ity University|



# **Notes** 

An operating system can be thought of as a resource allocator. CPU time, memory space, file storage space, input/output devices, and other resources (hardware and software) may be required to solve an issue on a computer system. The operating system functions as a resource manager, allocating resources to certain programmes and users as needed for their duties. The operating system must decide which requests for resources are allocated resources to operate the computer system fairly and effectively because there may be several, possibly conflicting, requests for resources. 

A control programme is an operating system. This application regulates the execution of user programmes in order to prevent computer faults and misuse. Operating systems exist because they are a practical solution to the problem of developing a usable computing system. A computer system’s primary objective is to run user programmes and solve user problems. 

While there is no commonly accepted definition of the term “operating system,” the following is a good place to start: 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

3 

The operating system of a computer is a collection of programmes that have two primary functions: 

|●<br>To manage the distribution and utilisation of computing system resources<br>|
|---|
|among multiple users and workloads, and<br>|



|●<br>|To create an interface between computer hardware and programmers that<br>|
|---|---|
||makes the creation, coding, debugging, and maintenance of application<br>|
||programmes easier and more feasible.<br>|



|The following are the functions that a good operating system should perform:<br>|
|---|



|●<br>By providing a user-friendly environment, it should operate as a command<br>translator.<br>|
|---|



|●<br>|It should make it easier to communicate with other users.<br>|
|---|---|
|●<br>|Facilitate the creation of directories and files, as well as the security option.<br>|
|●<br>|Provide methods to deal with the nitty gritty of I/O programming.<br>|
|●<br>|Make compilers available so that programmes can be translated from high-<br>level languages to machine language.<br>i|
|●<br>|Provide a loader programme to move the built programme code from the hard<br>drive to the computer’s memory for execution.<br>rs|
|●<br>|Assure that when the computer has multiple active processes, each receives<br>fair and non-interfering access to the central processor unit for execution.<br>e|
|●<br>|Make sure you have enough storage and that the right devices are assigned<br>to you.<br>v|
|●<br>|Allow users to save information in the form of files for long periods of time.<br>|
|●<br>|Allow users to share system resources when appropriate and safeguard them<br>against unauthorised or malicious involvement when necessary.<br>n|



**Notes** 

● It should make it easier to communicate with other users. ● Facilitate the creation of directories and files, as well as the security option. ● Provide methods to deal with the nitty gritty of I/O programming. ● Make compilers available so that programmes can be translated from highlevel languages to machine language. ● Provide a loader programme to move the built programme code from the hard drive to the computer’s memory for execution. ● Assure that when the computer has multiple active processes, each receives fair and non-interfering access to the central processor unit for execution. ● Make sure you have enough storage and that the right devices are assigned to you. ● Allow users to save information in the form of files for long periods of time. ● Allow users to share system resources when appropriate and safeguard them against unauthorised or malicious involvement when necessary. Though editors and translators, as well as numerous utility programmes (such as sort and file transfer programmes), are not normally considered part of the operating system, the operating system is responsible for giving access to these system resources. **Generations of Operating Systems** Over time, operating systems have progressed. In this section, we’ll take a quick look at the evolution of operating systems in relation to the progress of computer hardware and architecture. We’ll look at various generations of computers to see what their operating systems were like, because operating systems have historically been intimately related to the architecture of the computers on which they run. We may not be able to exactly match operating system generations to computer generations, but we can get a good notion of what’s going on. We may broadly split them into five generations, each of which is defined by hardware component technology, software development, and the manner in which computer services are delivered. **0th Generation** The term “0th generation” refers to the period of computing development that 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

4 

|preceded the commercial production and sale of computer hardware. We believe the<br>time period begins with Charles Babbage’s invention of the Analytical Engine. Following<br>that, John Atanasoff designed the computers in 1940; Howard Aiken and a group of<br>IBM engineers built the Mark I at Harvard in 1944; Wallace Eckert and John Mauchly<br>designed and built the ENIAC at the University of Pennsylvania in 1944; and John<br>Von Neumann, Arthur Burks, and Herman Goldstine developed the EDVAC in 1944-<br>46 (which was the first to fully implement the idea of the stored programme and serial<br>execution of instructions).<br>The growth of commercial computing and operating system software began with<br>the development of EDVAC. Electronic vacuum tubes were the hardware component<br>technology of the time. These early computers didn’t have an operating system; hence,<br>they didn’t have an operating system. Early programmes were written in machine<br>language, and each one contained instructions for starting the computer.<br>The manner of operation was known as “open-shop,” which meant that users<br>signed up for computer time, and when their time came, the entire (at the time, very<br>large) computer system was handed over to them. All machine set-up and operation, as<br>well as subsequent clean-up and preparation for the next user, were the responsibility<br>of the individual user (programmer). This approach was clearly inefficient, and it was<br>reliant on the individual programmers’ differing abilities as operators.<br>**First Generation (1951-1956)**<br>The release of Eckert and Mauchly’s UNIVAC I in early 1951, as well as the IBM<br>701 (also known as the Defence Calculator) a few years later, heralded the beginning<br>of commercial computing. The vacuum tube was once again the active component<br>technology in the first generation.<br>For a period, operations were carried out without the use of an operating system.<br>The mode was known as “closed shop,” and it was characterised by the appearance<br>of paid operators who would select the task to be executed, load the system with an<br>initial programme, run the user’s programme, and then select another job, and so on.<br>The operator’s routine grew when programmes began to be written in higher-level,<br>procedure-oriented languages.<br>The operator then chose a job, ran the translation programme to assemble or<br>compile the source programme, combined the translated object programme with any<br>existing library programmes that the programme might require for input to the linking<br>programme loaded and ran the composite linked programme and then repeated the<br>ity University Online|
|---|



|**Notes**<br>|
|---|



The operator then chose a job, ran the translation programme to assemble or compile the source programme, combined the translated object programme with any existing library programmes that the programme might require for input to the linking programme, loaded and ran the composite linked programme, and then repeated the process with the next job. 

Application programmes were run one at a time, and their data was obtained from a specific physical I/O device. They were translated with absolute computer addresses that bound them to be loaded and run from these reassigned storage addresses set by the translator. There was no way to move a programme to a new storage place for any reason. Similarly, if any of the devices that a programme is bound to is busy or malfunctioning, the application will not be able to execute at all. 

The inefficiencies inherent in the preceding ways of operation led to the invention of the mono-programmed operating system, which reduced human interference in job execution and gave programmers with a variety of useful features. The operating 

Amity Directorate of Distance & Online Education 

5 

##### **Unix Operating System and Shell Programming** 

**Notes** 

system consisted of a kernel that was continuously resident in main storage, as well as a task scheduler and a number of utility applications that were retained in secondary storage. 

Control or specification cards (computer programmes were submitted on data cards back then) notified the operating system of what system resources (software resources such as compilers and loaders; and hardware resources such as tape drives and printers) were required to run a particular application. The systems were created to be used in a batch processing environment. 

These systems continued to run under the supervision of a human operator who started them up by inserting a magnetic tape containing the operating system executable code into a “boot device” and pressing the IPL (Initial Program Load) or “boot” button to start the operating system bootstrapping process. 

“boot” button to start the operating system bootstrapping process. Once the system was loaded, the operator set the date and time, and then started the job scheduler programme, which read and interpreted the control statements, secured the necessary resources, executed the first user programme, recorded timing and accounting data, and then went back to start processing another user programme, and so on, as long as there were programmes waiting to be executed in the input queue. From hands-on operation through closed shop operation to the creation of monoprogrammed operating systems, the first generation witnessed it all. At the same time, programming languages were evolving away from fundamental machine languages, first to assembly language, and then to procedure-oriented languages, the most notable of which was John W. Backus’ invention of FORTRAN in 1956. However, other issues persisted, the most visible of which was the inefficient use of system resources, which was most noticeable when the CPU waited while the slower mechanical I/O devices received or wrote programme data. Furthermore, system protection was a problem because the kernel of the operating system was not protected against being rewritten by an incorrect application software. Furthermore, executing programmes did not safeguard other user applications in the queue from being destroyed. **Second Generation (1956-1964)** The second generation of computer hardware was distinguished by the use of transistors rather than vacuum tubes as hardware components. During this time, there were also some significant developments in hardware and software designs. For the most part, computer systems were still based on cards and tapes. The first widespread usage of random-access devices, like as discs, did not occur until the second generation. Large, centralised computers running mono-programmed batch processing operating systems handled the majority of programme processing. The most major advancements addressed the issue of excessive central processor latency caused by input/output activities that took too long. Remember that programmes were run by executing computer instructions in a strict sequential manner. As a result, the CPU’s high-speed electrical component was frequently forced to wait for I/O operations using mechanical devices (card readers and tape drives) that were an order of magnitude slower. 

Amity Directorate of Distance & Online Education 

6 

**Unix Operating System and Shell Programming** Near the end of the first generation, this problem led to the introduction of the data channel, an integral and special-purpose computer with its own instruction set, registers, and control unit designed to process input/output operations separately and asynchronously from the computer’s main CPU, and its widespread adoption in the second generation. Some I/O could be buffered via the data channel. That is, the input data for a programme might be read “ahead” from data cards or tape into a specific memory block known as a buffer. The data may then be transmitted from the buffer locations at the quicker main memory access speed rather than the slower I/O device speed when the user’s programme came to an input statement. Similarly, the output of a programme may be written to another buffer and then transferred to the printer, tape, or card punch. The data channel’s capacity to function asynchronously and concurrently with the main processor was what made it all work. As a result, slower mechanical I/O could be occurring at the same time as primary programme execution. I/O overlap was the name given to this process. A channel programme was set up by the operating system I/O control routines and activated by a particular instruction executed by the CPU to control the data channel. The channel then processed data to or from the buffer on its own. This allowed the CPU to communicate with the data channel in order to start an I/O operation. It was left to the channel to inform the CPU of events such as data errors and transmission completion. Initially, this communication was done through polling, in which the CPU would pause its work and poll the channel to see whether there was any new information. Because polling was clearly wasteful (imagine stopping your work every few minutes to go to the post office to see if an expected letter had arrived), another key second-generation innovation – the interrupt – was born. The data channel could send a message to the CPU, which was usually “I/O complete.” In fact, the interrupt concept was eventually extended from I/O to allow signalling of a variety of unusual events, including arithmetic overflow, division by zero, and time-out. Of course, interval clocks were added in tandem with the latter, and the operating system gained a means of recovering control from a programme that was running endlessly. The operating system was improved as a result of these hardware advancements. I/O and data channel communication and control became operating system functions, both to relieve application programmers of the difficult details of I/O programming and to protect the system’s integrity in order to provide better service to users by segmenting jobs and running shorter jobs first (during “prime time”) and relegating longer jobs 

|**Notes**<br>|
|---|



The operating system was improved as a result of these hardware advancements. I/O and data channel communication and control became operating system functions, both to relieve application programmers of the difficult details of I/O programming and to protect the system’s integrity in order to provide better service to users by segmenting jobs and running shorter jobs first (during “prime time”) and relegating longer jobs to lower priority or night-time runs. As additional utilities and application software components became available to programmers, system libraries grew more widely available and more comprehensive. 

To further reduce the I/O wait time, the system was set up to spool the input batch from slower I/O devices like the card reader to the much faster tape drive, and the output batch from the higher speed tape drive to the slower printer. The user submitted a job at a window, a batch of jobs was gathered and spooled from cards to tape “off line,” the tape was moved to the main computer, the jobs were run, and their output was collected on another tape, which was then sent to a satellite computer for off line tapeto-printer output. The user then went to the submission windows to pick up their output. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

7 

As random access devices were accessible at the end of this decade, tape- **Notes** oriented operating systems began to be superseded by disk-oriented ones. Users perceived a virtual machine as the operating system and more advanced disc hardware supported a growing percentage of the programmer’s work. The second generation was marked by rapid advancements in operating systems. It was also the time of sequential batch processing. However, the sequential processing of one job at a time remained a major drawback. As a result, CPU utilisation for I/O bound jobs remained low, as did I/O device utilisation for CPU bound jobs. Because computers were still enormous (room-size) and expensive equipment, this was a serious problem. In their computer services known as the time-sharing system, researchers began to experiment with multiprogramming and multiprocessing. The Compatible Time Sharing System (CTSS), created at MIT in the early 1960s, is one notable example. **Third Generation (1964-1979)** With the unveiling of IBM’s System/360 series of computers in April 1964, the third generation officially began. Integrated circuits (ICs) were introduced into hardware technology, which provided considerable speed and cost benefits. With the advent and broad adoption of multiprogramming, operating system development continued. More complex I/O buffering originally appeared in the form of spooling operating systems, such as the HASP (Houston Automatic Spooling) system that accompanied the IBM OS/360 system. These systems functioned by adding two new system programmes: a system reader for transferring input jobs from cards to disc and a system writer for transferring job output from disc to printer, tape, or cards. The spooling system’s operation was transparent to the computer user, who saw input flowing straight from the cards and output going directly to the printer, as it had been before. The concept of utilising the computer’s data channel I/O capabilities to its maximum potential continued to evolve. That is, designers realised that I/O only needed to be begun by a CPU command, and that the actual data transfer could be controlled by a separate, asynchronously functioning channel programme. It was possible to keep the slower mechanical I/O device operating by swapping control of the CPU between the currently executing user programme, the system reader programme, and the system writer programme. This reduced the amount of time the CPU spent waiting for I/O completion. As a result, system throughput and resource utilisation increased, which benefited both users and providers of computer services. This simultaneous running of three programmes (or, more accurately, seeming concurrent operation, because systems had only one CPU and could only execute one instruction at a time) necessitated the addition of new features and complexity to the operating system. First, because the input queue was now on disc, a direct access device, the system scheduler was no longer bound by the first-come-first-served policy, allowing it to choose the “best” next job to enter the system (looking for either the shortest job or the highest priority job in the queue). 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

8 

Second, because the user software, the system reader, and the system writer **Notes** would all be using the same CPU, some sort of processor allocation mechanism or policy was required. The CPU was dispatched to the reader, the writer, and the programme in that order because the goal of spooling was to increase resource utilisation by allowing slower I/O devices to run asynchronously with user programme processing, and because I/O processing only required the CPU for short periods to initiate data channel instructions, Furthermore, if something became available to read while the writer or user programmes were running, the reader programme would preempt the currently running programme to reclaim control of the CPU for its initiation instruction, and the writer programme would pre-empt the user programme for the same reason. The static priority rule with pre-emption was implemented as a system dispatcher programme in the operating system. Because more than one programme was resident in main storage at the same time, the spooling operating system had multiprogramming. Multiprogramming was further extended to include more than one active user application in memory at the same time. Both the scheduler and the dispatcher were upgraded to support this expansion. The dispatcher incorporated policies for allocating processor resources among the competing user programmes, and the scheduler was able to manage the different resource needs of the multiple continuously active used programmes. Furthermore, memory management became increasingly complicated in order to ensure that the programme code for each job, or at least the portion of the code that was being performed, was stored in main storage. Several major hardware developments enabled the introduction of large-scale multiprogramming, including: ● The widespread availability of big capacity, high-speed disc devices to handle spooled input streams and memory overflow, as well as the execution of multiple concurrently active programmes. ● Relocation hardware that allowed code blocks to be moved around inside memory without incurring unnecessary expense. ● Storage protection hardware is available to ensure that user jobs are protected from one another, and the operating system is protected from user programmes. ● In addition to I/O interruptions, some of these hardware developments included additions to the interrupt system to handle a range of external circumstances like as software faults, storage protection violations, and machine inspections. Furthermore, the interrupt system was used as a method for user programmes to seek services from the operating system kernel. ● With the introduction of privileged instructions, the operating system was able to maintain coordination and control over the numerous operations that were now taking place within the system. The successful deployment of multiprogramming paved the ground for the creation of a new computer service delivery model known as time-sharing. Several terminals, sometimes as many as 200, were connected to a central computer (hard wired or via telephone lines) in this setting. Users “logged in” to the central system at their terminals and interacted with the system. The multiprogramming operating system facilitated the 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

9 

system’s apparent concurrency. Users shared not only the hardware of the system, but **Notes** also its software resources and storage space. The third generation was an exciting moment for computer hardware development as well as the operating system that accompanied it. During this time, the issue of operating systems evolved into a prominent component of the computing field. **Fourth Generation (1979 – Present)** The appearance of the personal computer and workstation characterises the fourth generation. Miniaturization of electronic circuits and components continued, and the third generation’s component technology, large scale integration (LSI), was replaced by the fourth generation’s component technology, very large scale integration (VLSI). With its ability to incorporate thousands of transistors on a compact chip, VLSI enabled the development of desktop computers with capabilities that far outstripped those that filled entire rooms and floors of buildings just twenty years before. The operating systems that run these desktop machines have taken us full circle, back to an open shop atmosphere where each user takes up an entire computer for the duration of a project. This works better now, not only because advances in technology have made the virtual computer created by the operating system/hardware combination considerably easier to use, or “user-friendly,” in the terminology of the popular press. However, advances in hardware miniaturisation and technology have accelerated to the point that we now have low-cost workstation-class computers capable of multiprogramming and time-sharing. As a result, the operating systems that run today’s personal computers and workstations are quite similar to those that ran third-generation minicomputers. Microsoft’s DOS for IBM-compatible personal computers and UNIX for workstations are two examples. Many of these desktop computers, on the other hand, are now networked or distributed systems. In a networked system, each computer’s operating system is enhanced with communication features that allow users to log into any system on the network and move data between machines linked to the network remotely. From the user’s perspective, the machines that make up a distributed system operate as if they were a single processor system; a central operating system controls and makes transparent the location in the system of the specific processor or processors and file systems that are handling any given programme. **Types of Operating Systems** Modern computer operating systems can be divided into three categories based on the type of interaction that occurs between the computer user and his or her software while it is being processed. Batch, timesharing, and real-time operating systems are the three categories. **Batch Processing Operating System** Users submit jobs to a central location in a batch processing operating system environment, where they are collected into a batch and then placed on an input queue at the computer where they will be run. In this situation, the user has no contact with the work while it is being processed, and the turnaround time is the period from when the 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

10 

# **Notes** 

phrase. 

#### **Multiprocessing System** 

A multiprocessing system is a computer configuration that contains multiple independent processing units. Large computer hardware complexes encountered in major scientific or commercial applications are referred to as multiprocessing. 

#### **Networking Operating System** 

A networked computing system is a group of physical computers that are linked together. Each networked computer’s operating system must include, in addition to its own stand-alone functionality, provisions for handling communication and data transfer between the other computers with which it is connected. 

job is submitted until it is completed, and the results are available to be returned to the person who submitted it. **Time Sharing** Time sharing operating systems are another way of offering computing services. In this scenario, a computer provides online computing services to several or many users at the same time. The operating system facilitates, controls, and monitors the multiple users’ sharing of the core processor, memory, and other resources of the computer system. In this environment, the user has practically complete control over the programme throughout execution, and the computer’s response time should be only a few seconds. **Real Time Operating System (RTOS)** The third type of operating system is real-time operating systems, which are designed to support applications when response speed is critical to avoid errors, misrepresentation, or even disaster. Airlines reservations, machine tool control, and nuclear power plant monitoring are all examples of real-time operating systems. In this situation, the systems are built to be disrupted by external signals that require the computer system’s urgent attention. Machines, research instruments, and industrial systems are all controlled by these real-time operating systems. The user interface of an RTOS is often limited, and there are no end-user tools. An RTOS is responsible for managing the computer’s resources in such a way that each operation takes exactly the same amount of time every time it occurs. In a complex machine, having a part move faster just because system resources are available could be just as disastrous as having it not move at all because the system is overburdened. **Multiprogramming Operating System** A multiprogramming operating system provides for the storage of multiple active user programmes (or parts of user programmes) in main memory at the same time. As a result, a time-sharing system is clearly a multiprogramming system; but a multiprogramming system is not always a time-sharing system. A batch or real-time operating system could, and often does, have multiple active user programmes in main storage at the same time. “Multiprocessing” is another essential and all-too-similar phrase. 

Amity Directorate of Distance & Online Education 

11 

##### **Unix Operating System and Shell Programming** 

**Notes** 

Network operating systems are similar to single-processor operating systems in many ways. They clearly require a network interface controller and some low-level software to control it, as well as applications for remote login and file access, but these additions do not alter the operating systems’ fundamental foundation. 

#### **Desirable qualities of OS** 

The desirable qualities of an operating system are in terms of: Usability, Facilities, Cost, and Adaptability. 

- Usability 

- Robustness 

- Accept all valid inputs and can handle them. 

 Accept all valid inputs and can handle them. ● Consistency ● Proportionality ● Convenience ● Powerful with high level facilities. ● Facilities ● Sufficient for intended use ● Complete ● Appropriate. ● Costs ● Want low cost and efficient services. ● Good algorithms. ● Make use of space/time trade-offs, special hardware. ● Low overhead. ● Cost of doing nothing should be low. E.g., idle time at a terminal. ● Low maintenance cost. ● System should not require constant attention. ● Adaptability ● Tailored to the environment. ● Support necessary activities. Do not impose unnecessary restrictions. What are the things people do most make them easy? ● Changeable over time. ● Adapt as needs and resources change. e.g., expanding memory and new devices, or new user population. ● Extendible-Extensible ● Adding new facilities and features - which look like the old ones. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming Operating systems: Some examples DOS** The first widely used operating system for personal computers was DOS (Disk Operating System). It’s a master control programme that launches automatically whenever you turn on your computer (PC). DOS runs in the background of the computer, allowing you to run programmes and manage data. It is a Microsoft singleuser operating system for the PC. It is the fundamental control programme for Windows 3.1, 95, 98, and ME. It was the first operating system for the PC. To support current DOS applications, Windows NT, 2000, and XP imitate DOS. **UNIX** Sun Microsystems, Silicon Graphics, IBM, and a number of other businesses employ UNIX operating systems in widely sold workstation products. The Internet’s evolution and the remaking of computing as based on networks rather than individual computers were aided by the UNIX environment and the client/server application model. Linux, a UNIX clone that comes in both “free software” and “commercial” variants, is gaining traction as a viable alternative to proprietary operating systems. UNIX is written in the C programming language. AT&T developed both UNIX and C, which were freely supplied to government and academic institutions, allowing it to be ported to more machine families than any other operating system. As a result, the term “UNIX” evolved to mean “open systems.” The kernel, file system, and shell make up UNIX (command line interface). The Bourne shell (original), the C shell, and the Korn shell are the three main shells. The UNIX command set is extensive, with over 600 procedures that alter data and text in a variety of ways. Many instructions are cryptic, but the Motif GUI hides the DOS prompt, similar to how Windows hides the DOS prompt. Even with its various versions, UNIX is commonly utilised in mission critical applications for client/server and transaction processing systems. Sun’s Solaris, Digital’s UNIX, HP’s HP-UX, IBM’s AIX, and SCO’s UnixWare are the most extensively used UNIX versions. Because UNIX interfaces were provided to MVS and OS/390, which had UNIX branding, a substantial number of IBM mainframes run UNIX applications. Another UNIX variation, Linux, is also getting a lot of traction. **Windows** 

12 

# **Notes** 

Windows is a Microsoft personal computer operating system that, together with several widely used commercial applications like Microsoft Word and Excel, has become the de facto “standard” for individual users in most organisations and homes. If users’ PCs are connected to a network, Windows has built-in networking, which allows them to exchange files and apps. 

Windows clients are frequently connected to a network of UNIX and NetWare servers in large companies. Windows NT and 2000 server editions are increasing market share, enabling a Windows-only client and server solution. Microsoft, the world’s largest software corporation, as well as the Windows industry as a whole, which comprises tens of thousands of software developers, support Windows. 

Amity Directorate of Distance & Online Education 

13 

##### **Unix Operating System and Shell Programming** 

This networking support is what made Windows so popular in the first place. **Notes** Windows 95, 98, ME, NT, 2000, and XP, on the other hand, are complex operating systems. Certain hardware and software combinations might cause issues, and diagnosing them can be difficult. Every new version of Windows introduces interface changes that confuse customers and keep support staff busy, and installing Windows apps is also a challenge. Microsoft has put a lot of effort into making Windows 2000 and Windows XP more resistant to installation issues and crashes in general. **Macintosh** Apple Computer’s Macintosh (often known as “the Mac”), released in 1984, was the first widely-sold personal computer with a graphical user interface (GUI). The Mac was created with the goal of providing users with a natural, intuitive, and “user-friendly” computer interface. The mouse, the use of icons or small visual pictures to represent items or activities, point-and-click and click-and-drag actions, and a variety of window operating ideas are all examples of this. In its original Windows operating system, Microsoft was successful in integrating user interface features popularised by the Mac. 

computer interface. The mouse, the use of icons or small visual pictures to represent items or activities, point-and-click and click-and-drag actions, and a variety of window operating ideas are all examples of this. In its original Windows operating system, Microsoft was successful in integrating user interface features popularised by the Mac. The main disadvantage of the Mac is that there are far fewer Mac programmes available than there are for Windows. However, all of the essential apps are available, and the Macintosh is a machine that practically everyone can use. Data compatibility between Windows and Mac is a problem, but it is frequently exaggerated and easily resolved. The Macintosh has its own operating system, Mac OS, which is now known as Mac OS X in its most recent edition. Mac versions are now powered by the PowerPC microprocessor, which was developed collaboratively by Apple, Motorola, and IBM. Originally built on Motorola’s 68000 series microprocessors, Mac versions are now powered by the PowerPC microprocessor. While Mac users account for only approximately 5% of all personal computer users, they are extremely popular and nearly a cultural need among graphic designers and online visual artists, as well as the companies for which they work. **1.1.2 History of Unix** Unix is an operating system (OS) that controls how a computer functions by controlling the processor, memory, disc drives, keyboards, video monitors, and other peripherals, as well as doing useful activities for users. Unix was developed as a multiuser, multitasking system for programmers in the late 1960s. Unix was created with the goal of providing simple but powerful utilities that could be cobbled together in a flexible way to handle a wide range of tasks. Unix is designed for multiple users, which distinguishes it from other operating systems you may be familiar with (e.g., PC). As a result, multiple users may have multiple jobs running at the same time. Its original goal was to make software development easier. It is the major operating system used by physical scientists worldwide, and it is used by all supercomputing facilities. To put it frankly, if you work on the numerical side of physical sciences, you must learn how to use a Unix operating system. The fundamental distinction between the two is that 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

14 

# **Notes** 

Thompson built the first version of Unix after tossing around some ideas for a new system, which the pair would continue to develop over the next several years with the help of colleagues Doug McIlroy, Joe Ossanna, and Rudd Canaday. Some of Multics’ ideals were carried over into Unix, but the beauty of Unix back then (if not now) was in its less-is-more mentality. 

Five years later, in the Communications of the ACM (CACM), the magazine of the Association for Computing Machinery, Ritchie and Thompson would write, “A strong operating system for interactive usage need not be expensive either in technology or in human effort.” “We expect that Unix users will discover that the system’s most significant traits are its simplicity, elegance, and ease of use.” 

(1)  Unix development is backed by a corporation. This implies it is more stable and is preferred by individuals who value stability above all else. (2)  Linux is free and developed by a community of users. As a result, you get what you pay for, right? It does, however, have some stability difficulties and bugs are beginning to appear. However, faults are swiftly resolved, and fresh content, programmes, and functionality have soon eclipsed Unix. **3 basic entities of Unix OS are:** ● The Kernel: The Kernel is the heart of the UNIX operating system. Loaded upon system startup (boot); handles all of the system’s resources. Interpreting and executing shell commands, controlling the machine’s memory and assigning it to processes, and scheduling the work done by the CPUs are all examples of what it performs. ● Shell: When you log into a Unix system, you are automatically logged into a shell software. The shell is a command interpreter that takes each command and sends it to the kernel of the operating system to be executed. The outcomes of this process are then displayed on your screen. On most Unix systems, several shells are available, each with its own set of advantages and disadvantages. The Bourne Shell (sh), C Shell (csh), and Bourne Again Shell are all examples (bash). ● Services: Utilities UNIX has a large number of utility programmes, referred to as commands. The commands perform common tasks such as printing, modifying files, and so forth. Ken Thompson, a programmer at AT&T subsidiary Bell Laboratories, saw the month-long absence of his wife and little son in August 1969 as an opportunity to test his ideas for a new operating system. He spent one week on the operating system, a shell, an editor, and an assembler for a sluggish Digital Equipment Corp. (DEC) PDP-7 minicomputer, writing the first version of Unix in assembly language. Thompson and a colleague, Dennis Ritchie, had been feeling stranded since Bell Labs pulled out of a controversial project to develop a time-sharing system called Multics earlier this year (Multiplexed Information and Computing Service). They didn’t want to use any of the batch operating systems that were popular at the time, and they didn’t want to reinvent Multics, which they thought was hideous and bulky. 

Amity Directorate of Distance & Online Education 

15 

##### **Unix Operating System and Shell Programming** 

**Notes** 

It appears that they did. Unix would go on to become a cornerstone of IT, extensively used in universities, government agencies, and enterprises to run servers and workstations. The ACM awarded Thompson and Ritchie the A.M. Turing Award for contributions to IT in 1983, noting that “the concept of the Unix system has pushed a generation of software designers to new ways of thinking about programming.” 

#### **Early steps: Ken Thompson and Dennis Ritchie in the early days of Unix** 

Of course, Unix’s success did not come overnight. It was ported to the PDP-11 minicomputer in 1971, which was a more powerful platform than the PDP-7 on which it was designed. It was rolled out to a few typists in the Bell Labs Patent department, its first users outside the development team, with text-formatting and text-editing tools added. Ritchie created the high-level C programming language in 1972 (based on Thompson’s prior B language); Thompson then rewrote Unix in C, considerably increasing the OS’ portability across different computing environments. It was given the moniker Unics (Uniplexed Information and Computing Service), a play on Multics, along the line, and the spelling morphed into Unix. It was now time to get the news out. “The UNIX Time-Sharing System,” a CACM essay by Ritchie and Thompson published in July 1974, took the IT industry by storm. Until then, Unix had only been used by a few people at Bell Labs. But now, with the support of the Association for Computing Machinery (which one editor described as “beautiful”), Unix had reached a critical juncture. In his book The Daemon, the Gnu, and the Penguin, IT historian Peter Salus noted, “The CACM essay had a huge influence.” “Ken was soon inundated with demands for Unix.” **Hackers’ Heaven** Thompson and Ritchie were the quintessential “hackers,” combining exceptional ingenuity, brute force intelligence, and late-night work to tackle software challenges that few people were aware of. Their technique, as well as the code they produced, drew a lot of interest from university programmers and, later, from new firms without the massive budgets of IBM, Hewlett-Packard, or Microsoft. Other hackers, such as Bill Joy at the University of California, Rick Rashid at Carnegie Mellon University, and David Korn later at Bell Labs, wished for nothing more than Unix. In the CACM essay, Thompson and Ritchie said, “Nearly from the outset, the system was able to, and did, maintain itself.” “We were willing to change and rewrite the system and its software when new ideas were conceived, found, or suggested by others because all source programmes were always available and easily modified online.” In the 1970s, Korn worked as a programmer at Bell Labs and is now an AT&T Fellow. “One of the defining features of Unix was that tools could be built and replaced by better tools,” he recalls. “It wasn’t a one-size-fits-all situation where you had to buy into everything; you could actually create better versions.” He created the Korn shell, 

Amity Directorate of Distance & Online Education 

16 

|**Unix Operating System and Shell Programming**|
|---|



|**Notes**<br>|which is essentially a programming language for directing Unix activities and is currently<br>open-source software.<br>Salus, an author and technology historian, recalls his work as a lecturer at the<br>University of Toronto in the 1970s with the programming language APL on an IBM<br>System/360 mainframe. It wasn’t going well at all. However, a buddy at Columbia<br>University gave him a presentation of Unix running on a minicomputer the day after<br>Christmas in 1978. “I said, ‘Oh my God,’ and I became a total convert,” Salus adds.<br>He claims that the “pipe” function, which was introduced in 1973 and made it easy<br>to send the output of one application to another, was the most important element of<br>Unix for him. Many operating systems, including all Unix variants, Linux, DOS, and<br>Windows, have imitated the pipeline concept, which was pioneered by Bell Labs’<br>McIlroy.<br>Unix was created at Bell Labs in Murray Hill, New Jersey. Alcatel-Lucent/Bell Labs<br>is the source of this image.<br>Unix also had the advantage of not requiring a million-dollar mainframe to run on,<br>as Salus puts it. Because that’s all Thompson and Ritchie could get their hands on in<br>1969, it was written on the tiny and primitive DEC PDP-7 minicomputer. Salus recalls,<br>“The PDP-7 was almost incapable of anything.” “I got sucked in.”<br>Many others were addicted as well. Unix was widely adopted by university<br>researchers because it was simple and easy to modify, had low resource requirements,<br>and the source code was virtually free. For the same reasons, startups like Sun<br>Microsystems and a slew of now-defunct scientific computing firms like Multiflow<br>Computer chose it as their operating system of choice.<br>**Unix Offspring**<br>Because AT&T was prohibited by a federal consent order from straying from its<br>purpose of providing telephone service in 1956, Unix grew up as a non-proprietary<br>system. The corporation was allowed to develop software and even licence it for a “fair”<br>cost, but it was not allowed to enter the computer business.<br>Unix, which was developed without management’s approval, was initially regarded<br>as a curiosity and a legal issue at AT&T.<br>Then, in the late 1970s, AT&T understood it was dealing with a commercially<br>significant asset. As they explored for ways to safeguard Unix as a trade secret, its<br>ity University Online|
|---|---|



Then, in the late 1970s, AT&T understood it was dealing with a commercially significant asset. As they explored for ways to safeguard Unix as a trade secret, its lawyers began to embrace a more favourable interpretation of the 1956 consent decree. Unix licences banned colleges from utilising the Unix source code for study in their courses beginning in 1979, with the release of Version 7. 

“No problem,” claimed Andrew Tanenbaum, a computer science professor at Vrije Universiteit in Amsterdam who had been running Unix V6. In 1987, he created the open-source Minix operating system to operate on the Intel 80286 microprocessor as a Unix clone for use in his schools. 

Salus states, “Minix included all of the ideals of Unix, and it was a wonderful work.” “Only a significant programmer, someone with a thorough understanding of an operating system’s internals, could do that.” Linus Torvalds’ 1991 creation of Linux — if not exactly a Unix clone, surely a Unix look-alike — would be based on Minix. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

17 

Bill Joy, a doctoral student and programmer at the University of California at **Notes** Berkeley in the 1970s, received a copy of Unix from Bell Labs and recognised it as a good foundation for his own work on a Pascal compiler and text editor. Berkeley Software Distribution (BSD) Unix was created as a result of his and others’ modifications and additions at Berkeley. Joy handed out copies of 1BSD for $50 in March 1978. So, by 1980, there were two major Unix lines, one from Berkeley and the other from AT&T, and the stage was set for the Unix Wars. The good news was that software developers from all over the world could obtain Unix source code and modify it to suit their requirements and preferences. The bad news is that they actually did it. Unix became more popular, and its variations began to diverge. Joy co-founded Sun Microsystems in 1982 and offered the Sun-1 workstation, which ran a variant of BSD called SunOS. (Solaris would arrive ten years later.) The next year, AT&T published the initial version of Unix System V, a hugely significant operating system that would go on to become the foundation for IBM’s AIX and HewlettHP-UX. Packard’s **Unix Application Programming Interface** Many proprietary operating systems present application activity in a simplified manner. A typical programme reads data from a disc, tape, or terminal, then processes it. The output is saved to a disc, cassette, terminal, or printer. To support these types of capabilities, operating systems often provide simple to use, well-implemented facilities. New capabilities like as network access, multitasking, and interprocess connections are required as applications become more sophisticated. These capabilities are generally difficult to use, poorly documented, and only accessible through assembly code in older operating systems. When these characteristics are used in a software, the programme becomes substantially more complex and difficult to maintain. Because the C language was designed to construct an operating system rather than a standard “input-processing-output” application, using these complex features from the C language without creating any assembly language is fairly simple in UNIX. Furthermore, the documentation for these advanced capabilities follows the same structure and is located in the same area as the documentation for standard application calls. Users could create applications in C and take advantage of all of the operating system’s features after UNIX was deployed. Using these tools, application developers were able to swiftly construct considerably more sophisticated apps. When introducing new features to UNIX, such as networking, the development method is to create an application programme interface (API) in the C language to access the new functionality. UNIX system and application developers for the most part, code in the same language and use the same application programming interface. The operating system programmers in typical proprietary operating systems programme in assembly language and have access to numerous capabilities that the application developer does not. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

18 

**Unix Networking Notes** Version 4.2BSD, released in 1984 by the University of California at Berkeley, provided a comprehensive implementation of the TCP/IP networking protocols. Based on Ethernet networking, systems based on this and later BSD releases allowed multivendor networking functionality. Remote login, file transfer, electronic mail, and other vital networking technologies were included. UNIX networking enabled many different sorts of systems to share and use data as UNIX was ported onto more and more various types of computer hardware. As a huge distributed system, networks made up of many separate systems could be used. This capacity to share and mutually use data was substantially strengthened when SUN Microsystems incorporated NFS (Network File System). **Unix Popularity** The reader may be wondering at this point, “This guide is intended for people who are new to UNIX. What is the point of all this talk about programming and system programming?” Because the document uses UNIX’s history to explain why it is so popular, the answer is yes. Many hardware and software vendors have chosen UNIX because of application portability and system programming concerns. As a result of many vendors selecting UNIX, users can choose from a wide range of UNIX systems at competitive pricing. There are three main reasons for UNIX’s popularity (none of them are related to the user interface): ● Assembly language is used in only a small percentage of UNIX code. This makes installing UNIX on a computer vendor’s system extremely simple. Since 1985, UNIX has been the operating system of choice for practically all computer enterprises. As a result, UNIX runs on a wide range of computer platforms, which provides a user benefit. In addition to their proprietary operating systems, many traditional suppliers have made UNIX available on their systems. ● Many different sorts of programmes may be simply implemented under UNIX using the application programme interface, which eliminates the need to write assembly language. These applications run on a variety of hardware platforms from different vendors. Third-party software vendors can save money by providing a single UNIX version of their product instead of four vendor-specific versions that require four times the maintenance. ● Users can simply network several systems from various suppliers using vendorindependent networking. These characteristics of UNIX have aided its success since the mid-1980s. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

19 

**Notes** 

#### **User Interface** 

There has been no discussion of the UNIX user interface thus far. For skilled programmers, UNIX is a good operating system. Because the operating system was conceived and implemented by experienced programmers, it contains everything that an expert programmer requires, but little else. The on-line documentation known as “man-pages” or manual pages is a wonderful illustration of this. There is virtually little tutorial content in the material, which is totally reference oriented. The man pages are extremely beneficial to experienced programmers, but they might be daunting to newcomers. 

There has been a lot of work done in the last few years to improve the UNIX user interface. The inclusion of windowing interfaces on top of UNIX, such as X-windows, Suntools, NextStep, Motif, OpenLook, and others, has been the most spectacular endeavour. These windowing interfaces are constructed on top of UNIX to provide a more intuitive interface to UNIX. They do not affect UNIX itself. Each of the various user interfaces has its own set of benefits and drawbacks. All of these Graphical User Interfaces are currently undergoing extensive development (GUIs). 

Suntools, NextStep, Motif, OpenLook, and others, has been the most spectacular endeavour. These windowing interfaces are constructed on top of UNIX to provide a more intuitive interface to UNIX. They do not affect UNIX itself. Each of the various user interfaces has its own set of benefits and drawbacks. All of these Graphical User Interfaces are currently undergoing extensive development (GUIs). UNIX vendors have also worked to improve the user interface of their own versions of UNIX for users who do not use windowing interfaces. Despite all of these attempts, UNIX has a poor end-user interface. **User Portability** UNIX has a large user base of non-programmers, despite its poor user interface. The main reason for this is that UNIX runs on a wide range of computer systems, from modest PCs to the world’s largest supercomputers. After learning UNIX, a user’s skills can be used to a variety of platforms. “User portability” refers to a user’s ability to work on a variety of computer systems without having to retrain. Many users of other operating systems have switched to UNIX because they believe it is the “final” operating system they will need to learn. **Open Systems** In the field of international standards, there has been a recent effort to define what constitutes a “open system.” An open system is one that provides application portability, system interoperability, and user portability across a variety of hardware platforms from various computer vendors. UNIX is a good example of the benefits of having a “open system” for the user. 

Amity Directorate of Distance & Online Education 



<!-- Start of picture text -->
20 Unix Operating System and Shell Programming<br>1.1.3 UNIX Family<br>Notes<br>1909 named POP.7 operating system<br>Open source<br>1261 0 1263 Mieed/shared source 2971 to 21973<br>1974 to 1975 PWB/Unix osed source 2974 to 1975<br>1978 1978<br>1979 1.010 2.000 1979<br>Unix/32V<br>19801981 2.0t0 .1 System I 1981<br>1982<br>1983 B5D 4.2<br>1954<br>1985<br>1987 Unix-Illke syster B5D 4.3 1200 10 10 12<br>19881989 Syutgmv<br>1990<br>1991<br>1992 1992<br>1993 0.9502.2x<br>1994<br>1995 M2<br>1996<br>1997 aso 1<br>1998<br>1999 20510307<br>2000<br>2001 to 2004 2001 to 2004<br>2005 2005<br>2006 to 2007 2006 st= 2007<br>2006 Sots 2008<br>2009 2009<br>2010 201Φ<br>2011 2011<br>2002 to 2005 2012 to 2015<br>2016 2006<br>2007 2017<br>208 2018<br>2019 2009<br>Figure: UNIX Family tree<br>The UNIX family is large and diverse, and in this section, we’ll take a look at a few<br>of its most important members, focusing on the present state of the various operating<br>systems and their key characteristics.<br>Linux<br>Linus Torvalds, a Finnish student, founded Linux in 1991, and it is currently at<br>Version 2.6 as of this writing. Traditionally, Linux utilised a three-number naming<br>scheme, such as kernel version.majorrevision.minor revision, as in 2.4.28. A stable<br>version of the kernel had an even major revision number, while a development version<br>had an odd major revision number. The development version became stable (e.g., 2.1.x<br>2.2.x) at some time, and a new development version (e.g., 2.3.x) was established. The<br>purpose for updating to a new version number was always tied to a new feature. There<br>had been enough new features added and developed to warrant a change in the major<br>revision number.<br>Starting with the 2.6 tree, this paradigm has modified, partly because odd/even<br>major revisions resulted in an unstable tree that took years to stabilise. In the new<br>paradigm, feature development takes place within the same major revision number, and<br>an additional number is added to track patches, problems, and (most importantly for<br>us) security fixes applied throughout the minor revision release life. As a result, as of<br>2.6.27, the numbering is kernel version.majorrevision.minorrevision.extra version. 2.<br>Main kernel releases (also known as vanilla releases) are numbered sequentially,<br>making it simple to identify kernels affected by a given vulnerability. They’re the<br>Amity Directorate of Distance & Online Education<br>(c) Amity University Online<br><!-- End of picture text -->

21 

##### **Unix Operating System and Shell Programming** 

**Notes** 

releases with numbers that are lower than the one in which the problem was fixed but higher than or equal to the one in which the feature or bug was first introduced. Each version also includes a Changelog, which summarises the commit messages for the changes made, as well as a diff, which is a text file that illustrates where the code has changed. When looking for problems, this information is incredibly useful, especially when a bug fix may be overlooked and not deemed a security issue. 

Using the uname -r command, you may find out what kernel version is currently running on a specific machine: 

#### **linuxbox** 

But not everyone can live with a growing and potentially unstable kernel. $ uname -r 2.6.28.2 linuxbox$ In truth, the great majority of large/deployed corporate installations require the polar opposite: a robust, long-supported, and dependable system. For a production server, having a computer stop working because of a newly introduced functionality is unacceptable. As a result, a stable team has been established tasked with maintaining a set of feature-frozen versions. This task is usually overseen or assigned to someone who selects which bug fixes and patches should be put in the stable trunk. 

-r 2.6.28.2 linuxbox$ In truth, the great majority of large/deployed corporate installations require the polar opposite: a robust, long-supported, and dependable system. For a production server, having a computer stop working because of a newly introduced functionality is unacceptable. As a result, a stable team has been established tasked with maintaining a set of feature-frozen versions. This task is usually overseen or assigned to someone who selects which bug fixes and patches should be put in the stable trunk. Stable trees debunk our overly optimistic assumption that we can tell if a system is susceptible only by glancing at its version number. Because stable releases maintain the minor version number while integrating security updates from higher releases in the tree, our vulnerability may have been patched even though the number suggests otherwise. Stable releases, on the other hand, guarantee that no substantial redesigns have been incorporated and that no external patches have been made (as we will see later in this section), so they nevertheless provide us with some assurance about what to expect from the kernel. **Solaris/OpenSolaris** Sun Microsystems (recently subject to a potential acquisition by Oracle) maintains and develops the Solaris operating system, which supports the x86, x86-64, and SPARC architectures. Solaris 10, which was released in January 2005, is the most recent commercial release at the time of writing. A release is a kernel version freeze in which new features or changes are simply backported from the continuing development tree. Large swaths of patches are delivered on a regular basis, with names like Update 1 (U1), Update 2 (U2), and so on. The most recent upgrade is U8 as of this writing. The showrev –p tool can be used to inspect the current set of patches installed on a machine. Sun open-sourced a substantial portion of their operating system, including the kernel source code, in June 2005. (with just a small part of it available in binary form). OpenSolaris was born as a result. The OpenSolaris kernel is based on the Nevada development tree, which arose from the Solaris 10 tree. On the Opensolaris.org Web site, you may learn more about OpenSolaris, its licence, its connection to Solaris, and the motivations for its establishment. In 2008, the first OpenSolaris release, 2008.05, was released. OpenSolaris releases have been announced every six months since then. 

Amity Directorate of Distance & Online Education 

22 

**Unix Operating System and Shell Programming** OpenSolaris includes a new packaging method known as Image Packaging System (IPS), which is comparable to those used by many Linux distributions. We shall always refer to open source OpenSolaris systems in this book. However, because of the osmotic relationship between OpenSolaris and Solaris 10, many of the concepts covered here may also apply to Solaris (or require only slight modification). Checking the current running version of the kernel is as simple as executing the uname -a command in Linux: `bash-4.0$ uname -a SunOS opensolaris-devbox 5.11 snv_127 i86pc i386 i86pc bash-4.0$` The snv_ string, which identifies one of the biweekly Nevada releases, is what we’re looking for here. This is a pretty recent release at the time of writing, indicating that the computer is running so-called development bits. The /dev repository, to which the package management can be set to point, provides these. The /release repository is installed by default in OpenSolaris, and it is only updated once every major release of the operating system (in other words, roughly every six months, when a new release comes out). For paying clients, a third repository called /support is provided, which combines the stability of the /release repository with bug/security fix backporting. All of this highlights a significant distinction between OpenSolaris and Linux. Kernel versions are much more clear in OpenSolaris. Despite the fact that anyone can compile the kernel, OpenSolaris lacks the variety of options and combinations that Linux does. Because OpenSolaris, like Linux, values community and open development, it’s easy to keep track of changes between releases. Each changeset, as well as the kernel, is available through a public mercurial repository, making it simple to re-create a specific configuration. Additionally, all modifications are tracked each build at the OpenSolaris Download Center and are publicly available online. In terms of distributions, there are only a few OpenSolaris distributions, compared to the plethora of Linux distributions. Furthermore, at the time of writing, we can consider the kernel to be nearly same everywhere (in other words, those distributions do not maintain large sets of patches to the kernel). “The Bright Side of Distributions,” which we mentioned in the Tools & Traps sidebar, also applies to OpenSolaris. **BSD Derivatives** 

# **Notes** 

#### **BSD Derivatives** 

The main members of the BSD family are FreeBSD, NetBSD, and OpenBSD. We can roughly consider all of them as derivatives of the 4.4 BSD-lite operating system, which is the last release produced by the Computer System Resource Group at the University of California at Berkeley. 

### **1.1.4 Unix System Layered Architecture** 

Unix has a graphical user interface similar to the Windows operating system that makes it easy for navigation and a good supportive environment. The internal design view of this operating system can be known from its architecture. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

23 

> Applications **Notes** Shell System Calls Kernel Library Routines **Figure: Unix Architecture Unix Architecture** This operating system has a four-layered design. Hardware, Kernel, System Call Interface (shell), and application libraries/tools, utilities, and so on are all part of it. The kernel, which is at the heart of the architecture, is in charge of the computer’s hardware. The kernel and other libraries communicate using system calls. These libraries are made up of general functions and are based on system calls. Shell is a unique programme that serves as an interface to the architecture’s other apps. **Kernel** The kernel, as the operating system is known in UNIX, interacts directly with the hardware and offers services to the user programmes. These user programmes do not require any knowledge of the hardware. They only need to know how to interact with the kernel, and the kernel will take care of the rest. The fact that most well-written user programmes are independent of the underlying hardware, making them easily transferable to new platforms, has been one of UNIX’s biggest draws for programmers. A collection of standard system calls allows user programmes to communicate with the kernel. These system calls ask the kernel to deliver certain services. Accessing a file, such as opening, closing, reading, writing, linking, or executing it; starting or updating accounting records; changing ownership of a file or directory; changing to a new directory; creating, suspending, or killing a process; enabling access to hardware devices; and setting system resource limits are examples of such services. The UNIX operating system is a multi-user, multi-tasking system. Many users can be logged into a system at the same time, each executing many programmes. The kernel’s job is to keep each process and user distinct, as well as to control access to system hardware such as the CPU, memory, disc, and other I/O devices. Kernel is the primary core of this operating system, and it interacts directly with the machine’s hardware. Kernal’s primary functions are as follows: ● Computer hardware such as memory, disc, printers, etc.. are controlled by the kernel. ● The kernel schedules the processes, control and executes various userdefined tasks. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

24 

# **Notes** 

It serves as a conduit between the user and the kernel. Shell commands are used to interact with the shell. Shell has two major responsibilities: understanding user commands and executing them using the kernel, and giving users with the ability to write shell commands for a shell script to accomplish specified tasks. 

Various tasks which shell ask the kernel to do are 

- File opening. 

- File writing. 

- Executing programs. 

- Obtaining detailed information about the program. 

- Termination of the process. 

● Manages the data storage and control the computer accesses by several users. ● The kernel is composed of several sub-components such as configurations including boot code, device drivers to control hardware, header files. The kernel structure is built to support the most basic UNIX requirements. Which are listed below, divided into two groups. ● Process management. ● File management. **Process Management** Process management will handle resource allocation in the CPU, RAM, and services, to name a few things. **File Management** File management include keeping track of all the data in files that the process requires, as well as interfacing with devices and controlling data flow. **The Shell** Because it shows the user with only one prompt, the shell is commonly referred to as a command line shell. The user types a command; the shell executes it and then returns the user to the prompt when the command is complete. This is done line by line, which is why the phrase “command line” was coined. The shell software includes a way for customising each user’s setup needs and saving this data for later use. The user communicates with /bin/sh, which understands the user’s commands. Internal commands (set, unset) are processed by the shell, while external commands are referred to as programmes (ls, grep, sort, ps). There are a variety of command line shells available (user interfaces). ● Bourne (sh) ● Korn (krn) ● C shell (csh) The command interpreter in Windows is built on a graphical user interface. A lineoriented command interpreter is available in UNIX. It serves as a conduit between the user and the kernel. Shell commands are 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

25 

● Getting information about time and date. **Notes System Utilities** The system utilities are designed to be command and control tools that excel at a single task (e.g., grep finds text inside files while wc counts the number of words, lines and bytes inside a file). Instead of building a massive monolithic application software, users can solve problems by integrating various technologies. Linux’s system utilities, like those of other UNIX flavours, include daemons, which are server programmes that provide remote network and administration functions (e.g., telnetd provides remote login facilities, httpd serves web pages). **Application Programs** The emacs editor, gcc (a C compiler), g++ (a C++ compiler), xfig (a drawing package), and latex are some examples of application programmes (a powerful typesetting language). UNIX is a totally distinct operating system. Rather than kernel tasks inspecting a process’s requests, the process itself enters kernel space. This means that instead of waiting “outside” the kernel, the process enters the kernel itself (i.e., the process will start executing kernel code for itself). This may sound like a recipe for disaster, but a process’ ability to enter kernel space is tightly forbidden (requiring hardware support). On x86 for example, a process enters kernel space via system calls, which are well-known locations that a process must invoke to enter the kernel. The hardware is switched to the kernel settings when a process calls a system call. The process will be executing code from the kernel image at this point. Unlike when it was in user space, it now has complete control over the situation. Furthermore, the procedure can no longer be predicted. **1.2 Unix File System Introduction** In UNIX, a file is the fundamental unit for organising data. The UNIX file system is a logical way to organise, store, retrieve, manipulate, and manage data. The files are organised in a hierarchical file system, with directories containing files. The way UNIX treats files in general is a significant time-saver. Physical devices for example, are handled as files, allowing the same commands to be used for both ordinary files and physical devices. For example, printing a file (on a printer) is treated the same as showing it on the terminal screen. **1.2.1 Unix File System** Users generally conduct file-related actions when utilising a computer system: reading, writing, altering, creating, or executing files. And the file system is involved in these actions. As a result, readers must be familiar with the UNIX file system and file idea, as well as how they are maintained and represented in the operating system and saved on the disc. The file system structure, the file idea in UNIX, how to handle files and file systems, and file representation and storage will all be covered in this chapter. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

26 

# **Notes** 

In filenames, Windows does not distinguish between uppercase and lowercase letters. You may save a file called Notes.DOC and look for it by typing notes.doc in the search box. However, the UNIX file system is case-sensitive, which means that uppercase and lowercase letters are separated. NOTES, NOTES, and NOTES would be three separate files in UNIX. If you save a file called Music, you won’t be able to find it if you search for music. This also applies to UNIX commands. Typing EXIT will not work if you’re trying to log out with the exit command. By the way, since the first web server was built on a UNIX-based platform, and many web servers still run UNIX, URLs (web addresses) can be case-sensitive. 

#### **Filename Extensions** 

Filenames in Windows usually start with a basename, then a period, and a short filename extension. The extension is used by many Windows apps to determine how to use a file. A file named solitaire.exe for example, is believed to be a file named solitaire 

**Files** On the UNIX System, a file is the most fundamental structure for storing data (and on Windows systems, as well). A computer file is conceptually analogous to a paper document. A file is a sequence of bytes saved on a storage device, such as a hard disc, in technical terms. Any type of data that can be represented as a series of bytes can be stored in a file. Files include word processing documents, bitmap graphics, and computer applications. **Filenames** Every file has a name, which is referred to as a filename. A filename can be nearly any combination of characters, with a maximum length of 255 characters. (On some older versions of UNIX, if the first 14 characters of two filenames are identical, they are regarded the same, so be careful if you use long filenames on these systems.) Except for the null letter (ASCII NUL) and the slash (/), which have specific meaning in the UNIX file system, you can use any ASCII character in a filename. Between directories and files, the slash works as a separator. Despite the fact that UNIX permits you to include special characters in filenames, it is best to use alphanumeric characters (letters and digits) when naming files. When you use or show the names of files that contain non alphanumeric characters, you may run into issues. Although the following characters can be used in filenames, they should be avoided wherever possible. Many of these characters have unique meanings in the command shell, making their use in filenames tricky. ! (exclamation point) * (asterisk) {.} (brackets) # (pound sign) ? (question mark) ; (semicolon) & (ampersand) \(backslash) ^ (caret) I (pipe) () (parentheses) tab @ (at sign) "," (single or double quotes) space $ (dollar sign) < , > (left or right arrow) backspace **Capitalisation** In filenames, Windows does not distinguish between uppercase and lowercase letters. You may save a file called Notes.DOC and look for it by typing notes.doc in the search box. However, the UNIX file system is case-sensitive, which means that 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

27 

with the extension.exe, where the.exe extension indicates that the file is an executable **Notes** application in Windows. It will be more difficult to operate with the file on Windows if the file extension is changed or removed. In UNIX, file extensions are more of a convenience than a required part of the filename. They can assist you in remembering file content or organising your files, although they are usually optional. Many UNIX filenames, in fact, do not have an extension. An executable programme for example, would usually be called solitaire rather than solitaire.exe. Furthermore, with UNIX, filename extensions can be longer than three characters. Some people use the suffix.backup to denote a backup copy of a file, so notes.backup would be an additional copy of the file notes. Some programmes require or output a file with a certain filename extension. Files containing C source code for example, have the extension.c, so sorting.c is a C language file. In the same way, web browsers anticipate HTML files to end in.html, such as index.html. Some of the most widely used filename extensions are shown in the table below. **Table: File Type Extension** Extension File Type Extension File Type .au Audio MPEG video .mpg, .mpeg .c C language source .o Object file (compiled and assembled code) code .cc C++ source code .pl Perl script .class Compiled Java file .ps PostScript file .conf Configuration file .py Python script .d Directory .sh Bourne shell script .gif GIF image .tar tar archive .gz Compressed with .tar.Z, Files that have been archived with tar and gzip .tar.gz then compressed .h Header file for a C .tex Text formatted with Tex/LaTeX program .html Webpage .txt ASCII text jar Java archive .uu, .uue Uuencoded file java Java source code .wav Wave audio jpg, jpeg JPEG image .z Compressed with pack .log Log file .Z Compressed with compress A UNIX file can have a lot of different extensions. For example, the file book. tar.Z was archived using the tar programme (which adds the.tar extension) and then compressed using the compress utility (which adds the .Z). A single script can decompress and untar the file by taking the filename as input and interpreting each of the extensions to do the appropriate operation. The filename conventions in UNIX are sufficiently flexible to allow for some variation in filenames. The filename of a Perl programme could be program.perl, program.pl, or even just programme. For open files, you can even create your 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

28 

own file extensions. A text file containing research notes could be called res nov, ResearchNovember, or research.notes.nov. In this situation, the extension.nov only serves as a reminder that the notes are from November. It won’t change the way you work with the file. **1.2.2 Unix Paths** There should be means to get to the required directories and/or files when the complete file system is structured in a hierarchical manner. A specific route is required to reach any certain directory and/or file. The path to a file (of any type) in a file system is the path that is taken to get to that file. The UNIX file system is considered hierarchical because directories can contain other directories. A UNIX directory can have an unlimited number of files and directories. These file systems are called tree-structured file systems because each directory can branch into new directories and files. In most cases, tree-structured file systems are drawn upside-down, with the tree’s root at the top of the graphic. A typical hierarchical tree structure is shown in the diagram below. home dkraut liz raf Email Work notes-August inbox save sent final save **Figure: A sample directory structure** The root of every UNIX system is a directory called /. In the example above, root contains a home subfolder. There are three subdirectories inside home, each for a separate user on the system. One of these subdirectories is for the user with the login name raf; it has two subdirectories (Email, Work) and a file (notes.august); and other subdirectories or files can be found in those folders (inbox, save, sent,final, save). 

# **Notes** 

Your home directory is the directory in which you are placed when you log in. Every user on a UNIX system has their own home directory, which is commonly the same as their login name. You begin each login session at your home directory and work your way up and down the directory tree. (Some users have multiple home folders, each used for a different purpose, although this is not a problem for beginners.) A user can only have a certain number of folders; this limit is imposed by the system administrator to prevent a user from destroying a file system. 

#### **Pathnames** 

Figure above shows two files with the same name, but they are stored in distinct parts of the file system. In the Email directory, there is a save file, and in the Work 

Amity Directorate of Distance & Online Education 

29 

**Unix Operating System and Shell Programming** 

**Notes** 

directory, there is a save file. The UNIX System allows you to specify filenames that include the file’s location in the directory tree in order to identify files with the same name. 

This form of name is referred to as a pathname since it is a list of the directories you pass through on your way to the file. The path across the file system begins at root (/), and slashes separate the names of directories and files in a pathname. 

One of the save files for example, has the pathname 

```
/home/raf/Email/save
```

and the pathname for the other is 

```
/home/raf/Work/save
```

`/home/raf/Work/save` Full (or absolute) pathnames are those that track the path from the root to a file. A complete and unambiguous name for a file can be obtained by specifying a full pathname. The first slash (/) in a full pathname refers to the file system’s root. All of the other slashes separate directory names until the last slash divides the filename from the directory it’s in. When there are multiple levels of directories, such as in this filename, using complete pathnames can be inconvenient. `/home/dkraut/Work/cs106x/Proj_1/lib/Source/strings.c` There are two sorts of pathnames depending on the starting location from which a path is defined. They are ● Absolute pathnames. ● Relative pathnames. **Absolute Pathnames** A typical Unix file system, the path one has to take to reach the file sample starting from the root is /usr/mgv/sample. The path one has to take to reach the file date starting from the root is /bin/date. Such pathnames that start with a slash (/) (from the root) are called absolute pathnames. **Relative Pathnames** The current directory, also known as the current working directory, is the directory in which a user is now working. A path name that starts with the current working directory can be used to reach a directory or file beneath the current working directory. If usr is the current working directory, then the pathname mgv/sample can be used to access the file sample. Relative path names are pathnames that begin with the current working directory (without expressly specifying it). **1.2.3 UNIX File System Structure** The hierarchical structure of the UNIX file system, consistent treatment of file data, ability to create and delete files, dynamic growth of files, file data protection, 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

30 

# **Notes** 

Every non-leaf node of the file system structure is a directory of files, and files at the leaf nodes of the tree are either directories, regular files, or special device files in the file system hierarchy. The UNIX file system is organised as an upside-down tree with a single root node called the root directory (written as “/”); every non-leaf node of the file system structure is a directory of files; and files at the leaf nodes of the tree are either directories (Bach 2006; Floyd et al 1989; Sarwar et al 2006). 

As a result, the file system structure begins with a single root directory and can have an unlimited number of files and subdirectories beneath it. A hierarchy relationship exists between a directory and its subdirectories and files as a result of its structure. Figure below shows how a typical UNIX system is arranged. 

and treatment of peripheral devices (such as terminals and disc) as files are all characteristics of the system. The UNIX file system may be easily understood by users in three ways: ● How files are structured in the system. ● How files are kept on secondary storage. ● How files are read and written. On block media like drives, the UNIX kernel preserves regular files and directories. There could be multiple physical disc units in the system. Administrators can handle data stored on a disc more easily by partitioning it into numerous portions. Otherwise, the kernel interacts with file systems rather than discs on a logical level, considering each one as a logical device with a logical device number. Even though a computer system has several disc drives that contain user and system files, a user does not need to worry about which disc drive contains the file that is needed to access because the UNIX kernel provides its services transparently and hides the device distinction from users, even though a computer system has several disc drives that contain user and system files. A user does not need to worry about which disc drive contains the file that is needed to access because the UNIX kernel provides its services transparently and hides the device distinction from users who are familiar with MS-DOS and Microsoft Windows know that these operating systems can have several discs or partitions, such as C:, D:, E:, and so on. However, in UNIX, these drives or partitions are hidden from the users. All of the disc drives or partitions can be mounted on the same file system structure, allowing access to them as directories rather than named drives C:, D:, E:, and so on. The pathnames of files and directories on these discs or partitions can be specified as if they were part of the file system on a single partition of a single disc. The advantage of this technique is that users do not have to remember where their files (and directories) are located on the drive or partition. **File System Organization** Every non-leaf node of the file system structure is a directory of files, and files at the leaf nodes of the tree are either directories, regular files, or special device files in the file system hierarchy. The UNIX file system is organised as an upside-down tree with a single root node called the root directory (written as “/”); every non-leaf node of 

Amity Directorate of Distance & Online Education 



<!-- Start of picture text -->
Unix Operating System and Shell Programming 31<br>Root Directory Notes<br>bin dev ete tmp users usr unix<br>hà tty admin faculty project bin lib local<br>lee wang white<br>group passwd<br>work music<br>work Directory<br>text<br>filel file2<br>unix File<br>file3 file4<br>Figure: An example of UNIX directory tree<br>In above Figure, some of the standard files and directories are shown. Because<br>these folders and files are present in every UNIX operating system, users should be<br>aware of what they are, what they contain, and how they are utilised. A summary of<br>some of these directories can be seen in the table below.<br>UNIX standard directories<br>Amity Directorate of Distance & Online Education<br>(c) Amity University Online<br><!-- End of picture text -->

|<br>Directo|<br>ry Function|<br>Content|
|---|---|---|
|<br>|<br> <br>Root directory|<br>The main directory for the<br>whole file system|
|<br>/bin<br>/dev|Amity<br>The binary directory that contains bi-<br>nary (executable) programs of most<br>UNIX commands or links to executabl<br>files in some other directories<br>The device directory that contains spe<br>cial files for the I/O devices (such as<br>terminals, disk drives, CD-ROM drive,<br>tape drive, modem, network, printe<br>etc.) connected to the computer|<br> <br>cat, chmod, cp, csh, date, kill,<br>ksh, In, ls, mail, mkdir, more,<br>e mv, ping, ps, rm, rmdir, sh,<br>tar, vi, etc.<br>-cdrom (CD-ROM drive), con-<br>sole (the console), fd (floppy<br>drive), hd (hard disk or a par-<br>r, tition on à hard disk), isdn<br>(an ISDN connection), Íp (line<br>printer), midi (a mídi inter-<br>face), pty (pseudo terminal),<br>ram (RAM disk), tty (a ter-<br>minal), etc.|
|)<br>/etc|<br>The administrator directory that con- <br>tains commands and files for system <br>administration.|<br> <br> group, init, inetd.conf, lo-<br>gin, passwd, printcap, .pro-<br>file, rc.d, services, termcap,<br>etc.|



**Unix Operating System and Shell Programming** /lib The library directory that contains a Libraries for C, C++, FORcollection of files related to a high- TRAN, etc. level language in a single file called an archive; the archive file for a language can be used by applications developed in the language /tmp The temporary directory that contains All the files in this directory temporary files, used by several com- are deleted periodically in ormands and applications; the life of a der to prevent the disk from file in this directory is set by the ad- being filled with temporary ministrator and is usually only a few files minutes /users The user directory that contains the The files of users home directories of all the users of the system /usr It contains subdirectories that hold UNIX commands, language lithe UNIX utilities, tools, language li- braries, etc. braries, manual pages, etc. Two of those subdirectories are bin and lib, which contain binary programs of most UNIX commands and the language libraries, respectively _Note: The/bin directory is often a link to the/use/bin directory. The/etc. directory is of the system administrators, so common users cannot access into this directory. The/ lib directory is often a link to the/user/lib directory._ There are several files in the UNIX file systems that are worth explaining in detail: one is passwd, and the other is unix. Each line in the passwd file in the /etc directory contains user information for each user on the system. Seven fields are separated by colons on each line. The line should be formatted as follows. Login name: passworkd: user ID:group ID:user info:home Directory:login Shell The meaning for each field is listed in the following: ● login name, It is the login name tghat the user types in when logging in and with hich the system identifies the user. ● password. it is the password for the user, which contains the encryp[ted charactgers in older UNIX operating systems and the dummy x or * in newer systems (starting with System VR4). The ndewer versions of the UNIX 

32 

# **Notes** 

- password. it is the password for the user, which contains the encryp[ted charactgers in older UNIX operating systems and the dummy x or * in newer systems (starting with System VR4). The ndewer versions of the UNIX operating system store encrypted passwords in/etc/shadow. 

- user ID. It is an integer between O to 65535 assigned to the user, where 0 is assigned to the superuser and 1-99 is reserved. 

- grouID. It identifies the group that the user belowng to, and it also is an integer between 0 and 65535, with 0-99 reserved. 

- user info. It contains information about the user, such as the user’s full name. 

- home directory. It holds the sbsolute pathname for the user’s home directory. 

login shell. It holds the absoklute pathname for the user’s login shell. When the user logs on, the system executes the command corresponding to the pathname listed in this field. 

Amity Directorate of Distance & Online Education 

33 

**Unix Operating System and Shell Programming** 

**Notes** 

For example, the following line from the etc/passwd file on the system is for the user of wang. 

wang:x:120:101:wang wei:/users/project/wang:/usr/bin/sh 

where the login name is wang, the password field contains x, the user ID is 120, the group ID is 101, the personal information is wang wei, the home directory is/users/ project/wang, and the login shell is /usr/bin/sh, which is the Bourne shell. 

The unix file in the root directory holds the binary program of the UNIX kernel to be loaded into memory at system booting time. For different UNIX operating systems, the unix file can have different names and also can be located in different directories. For example, in BSD, it is vmunix in the root directory; in Sun’s Solaris system, it is unix in / kernel directory **Home and Working Directories** When a user logs in, the UNIX system creates a home directory for them. The directory in which the user is working is termed the working directory (also known as the current directory). For example, the wang directory is the login home directory for the username wang. For the C and Korn shells, the tilde (∼) character can be used as the shell metacharacter for the home directory. You can use instead of for the working directory .(dot). The parent directory of the working directory is replaced with..(double dots). **Absolute and Relative Pathnames** The pathnames are useful for accessing directories and files because the UNIX file system is organised in a hierarchy. To indicate a file or directory location, use its pathname. A pathname serves like the address of the directory for file in the UNIX file system. An absolute pathname instructs the path of directories to travel from the root to the directory or file the user wants to go into because the UNIX file system organises its files and directories in an inverted tree structure with the root directory at the top. A relative pathname, which indicates the position relative to the working directory, can also be used to locate a file or directory. A relative pathname always traverses from the current directory to the location or file that the user desires. The slash (/) at the beginning of the pathname denotes the root, hence an absolute pathname must begin with a slash (/). However, because all relative pathnames begin with the working directory, they never begin with a slash. A relative pathname can have distinct destinations for different users, whereas an absolute pathname can be used by any user from anywhere in the file system structure. Put slashes (/) between directory names in a pathname. Pathnames can be written in three ways as follows: ● Starting from the root directory. That means, it is an absolute pathname. ● Starting with the working directory. That means, it is a relative pathname. ● Starting with the user’s home directory or the parent directory of the working directory. That means, it is also a relative pathname. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming UNIX Inodes and Data Structures for File System** The internal representation of a file in the UNIX kernel is provided by an inode, which is a data structure that comprises a description of the file data’s disc layout, the file owner, access permissions, and access timings. The term inode is an abbreviation for index node. Every file has one inode, although it may have multiple links, each of which maps to the inode through a pathname. When a process refers to a file by its name, which is often a pathname with several components separated by slashes, the kernel parses the file name one component at a time, ensures that the process has permission to search the path’s directories, and finally obtains the file’s inode. When accessing files, the kernel reads the inode list from the file system on the disc and stores it in an in-core inode table in main memory. The file table and the per-process file descriptor table are two further data structures in the kernel that are used to manage the file system. The file table is a global kernel structure, although each process has its own perprocess file descriptor table. When a process uses the open or create system calls to open or create a file on behalf of a user, the kernel allocates an entry from each table corresponding to the file’s inode. The state of the file and the user’s access to it are managed by entries in the three structures — per-process file descriptor table, file table, and inode table. The file table stores data such as the open process’s access permissions and the byte offset in the file where the user’s next read or write will begin. All open files for a process are stored in the user file descriptor table. The kernel returns a file descriptor, which is an index into the user file descriptor table, when the open or create system calls are used. The kernel utilises the file descriptor to access the user file descriptor table and follows its reference to the file table when performing read and write system calls. Then it follows the file table’s pointers to inode table entries. Finally, the kernel deduces the data in the file from the inode. **1.2.4 Inode** An inode is a small table (on disc) that is associated with each file under UNIX. A file’s properties, including the structure of its data on disc, are described by an inode, which is a record. Inodes persist on disc in a static state, and the kernel reads and manipulates them in main memory. The following fields make up disc inodes: 

34 

# **Notes** 

- File owner identifier: The collection of people who have access rights to a file is defined by the file’s ownership, which is divided between an individual owner and a group owner. All files in the system are accessible to the supervisor. 

- File type: Regular, directory, character, or block special files, as well as pipelines, can be used. 

- File access permission: The system divides files into three classes: the file’s owner and group owner, as well as other users; each class has different access permissions to the file, including the ability to delete, write, and execute it. Although a directory is a file, it cannot be executed; nonetheless, 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

35 

execution permission for a directory grants the ability to search for a file name **Notes** within the directory. ● File access times: Giving the date and time the file was last changed and accessed. Furthermore, the inode contains 15 pointers to disc blocks storing the file’s data contents. The first 12 of these pointers (as indicated in the diagram below) refer to direct blocks, which are addresses of blocks that hold the file’s data. Because a copy of the inode is retained in main mem.ory while a file is open, data for small files (no more than 12 blocks) can be referenced instantaneously. If the block size is 4K, the inode can access up to 48K bytes of data directly. Inode Data Block Disc Block No. 0 Disc Block No. 1 Disc Block No. 2 Disc Block No. 3 Disc Block No. 4 Disc Block No. 5 Disc Block No. 6 Disc Block No. 7 Disc Block No.8 Disc Block No. 9 Disc Block No. 10 Disc Block No. 11 Single indirect Double indirect Triple indirect Pointer to data blocks Pointer to data blocks **Figure: Direct and indirect block of inode** The inode’s following three pointers are to indirect blocks. The indirect blocks are each of the major block sizes if the file is large enough to utilise indirect blocks; the fragment size only applies to data blocks if the file is large enough to use indirect blocks. The address of a single indirect block is the first indirect block pointer. The single indirect block is an index block, which contains the addresses of blocks that do contain data rather than data itself. Then there’s a double-indirect-block pointer, which is the address of a block that contains the addresses of blocks that contain pointers to the data blocks themselves. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

36 



<!-- Start of picture text -->
Amity Directorate of Distance & Online Education<br><!-- End of picture text -->

The address of a triple indirect Mock would be in the last pointer, but it is **Notes** unnecessary. Because the minimal block size for a file system in 4.2BSD is 4K, files with as few as 232 bytes will only employ double indirection, not triple. Because each block pointer is 4 bytes long, we have 49,152 (4K x 12) bytes accessible in direct blocks, 4,194,304 bytes accessible via single indirection, and 4,294,967,296 bytes accessible via double indirection for a total of 4,299,210,752 bytes, which is larger than 23? bytes. Because the file offset in the main RAM file structure is saved in a 32-bit word, the value 232 is crucial. As a result, files can’t be more than 232 bytes long. The real maximum file size is 2 bytes since file pointers are signed integers 232-1 (for looking backward and forward in a file). For the most part, two gigabytes is sufficient. **Contents of an Inode** An inode is a data structure that contains file metadata. The following contents of a file are saved in the inode: ● User ID of file ● Group ID of file ● Device ID ● File size ● Date of creation ● Permission ● Owner of the file ● File protection flag ● Link counter to determine number of hard links **Inode Table** When a file system is built, the inode table is created, which contains all of the inodes. The df -i command can be used to determine how many inodes in the filesystem are free and underutilised. root@JavaTpoint:~ root@JavaTpoint:~# df -i Filesystem Inodes IUsed IFree IUse% Mounted on /dev/sda7 2867200 165612 **2** 701588 6% udev 209122 529 208593 1%/dev tmpfs 212761 466 212295 1%/run none 212761 3 212758 1%/run/lock none 212761 7 212754 1% /run/shm root@JavaTpoint:~# **Inode Number** Each inode has a unique number, which may be viewed with the ls -li command. 

**Unix Operating System and Shell Programming** 

37 

sssit@JavaTpoint:~ **Notes** sssit@JavaTpoint:~$ ls -li Disk1 total 309892 660058 -rw-r--r-- 1 sssit sssit 317320273 Aug 28 2011 oracle-xe-11.2.0-1.0.x86 64.rpm 660059 drwx--...- 2 sssit sssit 4096 Aug 28 2011 response 9ss sss 2 ..-x t9009t 4096 Aug 28 2011 upgrade sssit@JavaTpoint:~$■ **1.3 Process** A process is a running instance of a software that is currently in use. It is made composed of programme instructions, data read from files, data from other programmes, and user input. **1.3.1 Basic Concept of Process** All processes in the Unix system are generated when an existing process calls the fork system call to establish a new one. Bootstrapping is the first process in the Unix system, commonly known as process 0. Bootstrapping or booting is the process of starting a computer. A computer does a self-test and loads a boot programme from the boot device into memory during bootstrapping. The boot software installs the kernel and provides control to it, which configures the devices, verifies hardware status, identifies new hardware, and initialises existing devices and system processes. The kernel creates an init process with process identification 1 after conducting these initial actions (PID 1). Process 0 is part of the kernel and serves as a scheduling mechanism (or swapper). It also performs the function of swapping or moving in and out of processes. While the system is functioning, the init process is always running in the background. It is the forerunner of all subsequent processes. The getty process, which allows users to log in to the Unix system, is forked by the init process. When a user logs in, the command shell is the initial process that executes, from which additional processes fork in response to the user’s commands, applications, utilities, and so on. Note; The process that calls for is known as the parent process and the process that is created through fork is known as the child process. The child process is an exact clone of the parent process. Both these processes share the same memory, registers, environment, open files, etc. In addition, the parent and child processes ahve separate address spacess enabling them to execute independently. A process operates in either user mode or kernel mode: **User mode** User mode is the mode in which user-related processes are carried out. This mode executes the user’s commands, programmes, utilities, and so on. The code in the user mode operates under a non-privileged protection mode since these processes are basic. When a user’s process asks services from the operating system via a system call, or when an interrupt occurs during events such as timers, keyboard, and hard disc input/output (I/O), the operating system switches from user to kernel mode. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

38 

**Kernel mode** System processes, that is, processes relevant to controlling a computer system and its resources, are executed in kernel mode. In this mode, operations for allocating memory and accessing hardware peripherals like printers and disc drives execute. These operations are critical in nature, meaning that if they are not managed appropriately, they can cause an operating system to become unstable. As a result, these processes are operated in privileged protection mode for security reasons. A block diagram (Block diagram of kernel architecture) of the kernel architecture can assist you understand the user and kernel modes. Users execute their processes in user mode, as seen in the Block diagram of kernel architecture below. When a user process requires a kernel service (such as memory, a disc file, a printer, or other hardware peripherals), it uses the system call to communicate with the kernel. Kernel-mode functions are known as system calls. As a result, the user process shifts from user mode to kernel mode while executing system calls. The two basic components that make up the kernel are shown in Figure Block Diagram of Kernel Architecture: User User mode Kernel mode System call inteface File Process subsystem control subsystem Buffer Interprocess communication cache Scheduler Device Memory drivers managerent ↑ Hardware drivers/Interface ← Hardware 

# **Notes** 

**Figure: Block diagram of kernel architecture** 

#### **File Subsystem** 

The file subsystem is in charge of the Unix system’s files. We learned in the previous chapters that everything in Unix is in the form of files, including all devices and peripherals. The file subsystem is in charge of managing communication between the hardware and its associated device drivers. The file subsystem also manages the buffers that are used to store data that is either fetched from devices or is to be written to devices. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

39 

**Notes** 

#### **Process Control Subsystem** 

All of the tasks required for proper process execution are managed by the process control subsystem. It allots memory to the processes and schedules, synchronises them, and even allows them to communicate. Processes are essentially executable files that are used to perform specific tasks. The process control system works with the file subsystem to load the executable file into memory and then executes it to accomplish the appropriate action. The following three modules make up the process control subsystem: 

#### **Interprocess Communication** 

An application is frequently made up of numerous processes that run at the same time. Furthermore, the data generated by one operation must be fed into another for additional processing. This module synchronises and performs all of the operations required to establish communication between the various processes. Process synchronisation means that the module maintains locks when two processes update the same type of information, ensuring that no two processes update the same data at the same time. 

time. Furthermore, the data generated by one operation must be fed into another for additional processing. This module synchronises and performs all of the operations required to establish communication between the various processes. Process synchronisation means that the module maintains locks when two processes update the same type of information, ensuring that no two processes update the same data at the same time. **Memory Management** This module is in charge of memory management. It gives the required process enough memory. If the memory is insufficient, it transfers a subset of the current process’ pages to secondary storage, freeing up space for the required process. Furthermore, when the process is terminated, it frees the memory assigned to it so that it can be used by another process. **Scheduler** This module’s job is to retrieve ready-to-run processes from memory and assign the CPU to them. Its job is to find the next process and schedule it for execution when the current process is suspended for some I/O task. In addition, when some higher priority process comes in, the scheduler pre-empts the present process and brings in the higher priority process and assigns the CPU to it. The file and process subsystems are both utilised to manage a system’s hardware. These work with the drivers and hardware interface (part of the kernel) to get the hardware to do what it’s supposed to do. We’ll now go through the processes in greater depth, including the segments that form them and the structures involved in their management. **Process Address Space** Each process has its own address space in which it runs. A stack, data, and code area are all part of a user mode process. When in kernel mode, the process employs a kernel stack to address the kernel data and code sections. In a nutshell, a process is divided into three parts: ● Text: It represents the executable instructions, or software code. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

40 

# **Notes** 

- Process identifier (PID): This is a one-of-a-kind number that is assigned to a process to identify it. 

 ● ● execute. 

- User identifier (UID): This is the user ID for the person who started the process. The process identification also includes the user’s group ID (GID), effective user ID (EUID), set user ID (SUID), file system user ID (FSUID), effective group ID (EGID), set group ID (SGID), and file system group ID (FSGID), as well as the user’s effective group ID (EGID), set group ID (SGID), and file system group ID (FSGID). 

- Parent process identifier (PPID): This is the parent process’s identification, which was used to create the process. 

Program counter: It saves the address of the next instruction that this process will execute. 

● Data: It is a representation of the programme variables and other data that the programme code processes. It is a global content that the programme and its subroutines can access (if any). ● Stack: It is a programme segment that is used to store information about parameters, return addresses, and other things while implementing procedure calls. A memory heap is used to hold the dynamic structures in addition to these three parts. These dynamic structures are those that are created during the process execution and successfully removed once their task is completed; that is, the resources allocated to the dynamic structures are immediately freed once their purpose is completed, allowing those resources to be reused by other structures. **Process Structure** A process structure is a sophisticated set of data structures that offer all of the information needed by the operating system to manage and dispatch processes. To keep track of that process, it comprises of an address space and a collection of data structures in the kernel. The execution code, data, signal handlers, open files, and other items are all stored in the address space. The following data structures describe the information about processes: **Process Table** The process table (also known as the kernel process table) is a collection of structures with one entry for each process. Every process entry is kept in main memory because it contains process control information that the kernel needs to manage the process. The process control block (PCB), often known as the process entry, provides the following information: **Process State** It indicates the current status of the process, such as ready, running, waiting, sleeping, or zombie. **Process Identification Information** It consists of the three elements listed below and uniquely identify a process:  Process identifier (PID): This is a one-of-a-kind number that is assigned to a process to identify it. 

Amity Directorate of Distance & Online Education 

41 

**Unix Operating System and Shell Programming** 

**Notes** 

CPU registers: It facilitates the start of the process by utilising general-purpose and other registers. 

CPU scheduling information: It includes an algorithm for determining the process’s scheduling. 

Memory-management information: It keeps track of how much memory is utilised and released by the process. 

Accounting information: It keeps track of things like process counts, job numbers, and CPU usage. 

I/O status information: It keeps track of things like the list of I/O devices and the status of the process’s open files. 

**User Area** The Unix kernel runs in the background of specific processes. In the context of a procedure, the user area (U area) refers to private information. The following items are found in the U region of a process: ● User IDs that determine user privileges ● Current working directory ● Timer fields that store the time the process spent in the user and kernel modes ● Information for signal handling ● Identification of any associated control terminal ● Identification of data areas relevant to I/O activity ● Return values and error conditions from system calls ● Information on the file system environment of the process ● User file descriptor table that stores the file descriptors of the files that the process has opened You may recall that an inode stores all of a file’s metadata, including file data, access permissions, and access times. Inodes are preserved in the inode table. The file table and the user file descriptor table are two further file structures in the kernel, in addition to the inode table. **File Table** It is a global kernel structure that stores information such as the file’s byte offset and the place from where the next write/read operation will begin mode of opening, as well as the reference count of all currently opened files. The permissions assigned to the process are also stored in the file table. **User file Descriptor Table** Per process, a unique file descriptor is assigned. It maintains track of the files that the process opens. The kernel returns a file descriptor when a process opens or creates a file, which is recorded as a new entry in the user file descriptor table. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

42 

**Notes** User file descriptor table File table Inode table **Figure: Relation between user file descriptor tables, files table, and inode table** The file descriptor in the user file descriptor table is located for reading and writing into a file, and pointers from it to the file table and inode table are used to access or write the file contents. Let’s look at the next structure that keeps process-specific information after we’ve gotten a handle on the process table. **Per Process Region Table** Because each process is associated with a per process region (pregion) table, the kernel process table points to it. The region table for each process points to the region table to show which regions are private to it and which are shared with other processes. This means that a region table entry may be shared with other processes as well. The following information about a pregion is kept in the per process region table: ● A pointer to an inode of the source file that contains a copy of the region, if any exists ● The virtual address of the region ● Permissions of the regions, that is, whether the region is read-only, read– write, or read– execute ● The region types (e.g., text, data, and stack) **Region Table** A region is a continuous portion of the address space of a process, such as text, data, or stack. Region table entries indicate whether the region is shared or private. They also indicate where in the memory the region is located. The following information is stored in a region table: 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

43 

Region table **Notes** U area Text User file Data Process table descriptor Stack table Process1 Process2 U area User file Region shared descriptor by two processes table Text Data Stack Per process region table **Figure: Structures that make up a process** ● Pointers to inodes of files in the region ● The type of region ● Region size ● Pointers to page tables that store the region ● Bit indicating if the region is locked ● The process numbers currently accessing the region **Creation and Termination of Processes** We can construct our own processes in addition to the built-in processes that are created automatically when the Unix system is booted. In addition, after their tasks are accomplished, the processes can be terminated to free up the resources they have accumulated. System resources such as memory, storage space, and CPU time are all consumed by processes. When multiple processes are executing at the same time, the kernel allocates system resources to one of them while keeping the others waiting. **1.3.2 Process State Diagram** The fork command creates a process, which is either kept in memory in a ready to run state or swapped out to the secondary memory in a ready to run swapped out state, depending on the availability of the primary memory, as depicted in Fig. below shows various stages of a process. The kernel keeps track of the processes in memory that are ready to execute and schedules them according to the operating system’s logic. When the process is scheduled, it runs in kernel mode, which means it enters the kernel running state. If a process with a higher priority is scheduled, the process can be shifted to the pre-empted state from the kernel running state. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

44 



<!-- Start of picture text -->
fork<br>Notes<br>Created<br>Preempted<br>return enough not enough memory<br>to user memory (swapping system only)<br>User<br>Running preempt<br>swap out<br>return reschedule Ready to Run →Ready to Run<br>In Memory Swapped<br>process swap in<br>system call,<br>interrupt Kernel<br>Running<br>interrupt, sleep wakeup wakeup<br>interrupt return exit<br>Zombie Asleep in swap out Sleep,<br>Memory Swapped<br>Figure: Different states of a process<br>As a result, process switching occurs, with the current process being preempted<br>and another process being scheduled to move to the kernel operating state.<br>Furthermore, a process executing in kernel mode can switch to user mode, or the user<br>running state. In addition, a process in the kernel operating state can enter the sleep<br>state while waiting for an event to occur (like waiting for the user to enter some data).<br>This stage is referred to as “asleep in memory.” In the kernel running state,<br>a process can also terminate by moving to the zombie state. A zombie process is a<br>finished child process that has issued a SIGCHLD signal to its parent, allowing it to read<br>its exit status. Until and unless the parent reads the child process’s departure status, its<br>entry in the process table remains.<br>If the event that it was waiting for occurs, the process sleeping in memory can<br>either be swapped out to secondary storage to sleep and swapped out or woken up to<br>go to the ready to execute in memory state. The process will be moved from the sleep<br>and swapped out states to the ready to run swapped out state, where it will wait for the<br>swapper to move it to the ready to run in memory state whenever it is required.<br> Note: When a process is required, the space for it is created in the primary memory and<br>is swapped into the primary memory by the swapped switching it to the ready to run state.<br>When the user requires it, the process in the pre-emption state returns to the user<br>mode, i.e., the user operating state. When an interrupt occurs, a system call to access<br>operating system services is made, or a fault or exception occurs, the process running<br>in user mode changes to kernel mode.<br> Note: The scheduler decides the process that has to be submitted next to the CPU for<br>action.<br>Amity Directorate of Distance & Online Education<br>(c) Amity University Online<br><!-- End of picture text -->

**Unix Operating System and Shell Programming** 

45 

|**Notes**<br>The different states of a process are briefly described in below table:<br>e<br>|
|---|
|<br>State<br>Description|
|y Onlin<br>User running<br>The process executes in user mode.<br>Kernel running<br>The process executes in kernel mode.<br>Ready to run in memory<br>The process is ready to run as soon as the scheduler schedules it.<br>Asleep in memory<br>The process is unable to execute until an event occurs; the process is in main memory<br>(a blocked state).<br>Ready to run, swapped outThe process is ready to run, but the swapper must swap the process into the main memory<br>before the scheduler can schedule it to execute.<br>Sleeping, swapped<br>Thes   s e  s a  a g  s sd rage<br>(a blocked state).<br>Pre-empted<br>The process is in the suspended mode as the higher priority process is scheduled and<br>switched to the kernel running state.<br>Created<br>The process is newly created and not yet ready to run.<br>Zombie<br>The process has completed execution and is currently dead, but stil has an entry occupied in<br>the process table, waiting for the parent to read its exit status.|
|**1.3.3 Type of Shells**<br>At the very least, every Unix system has a shell. A shell is a kernel-based<br>application that functions as an agent or interface between users and the kernel,<br>and hence the hardware. In the MS-DOS environment, it’s similar to command.com.<br>A command interpreter or processor is referred to as a shell. The shell displays a<br>command line prompt (typically a $ or a percent sign) where the user can type any Unix<br>command as soon as the system is successfully booted. After taking the command,<br>the shell parses it, evaluates variables (if any are available), performs command<br>replacement, interprets metacharacters like * and? (if any are present), and determines<br>the PATH. The kernel is then given this basic command line to execute.<br>**Figure: Unix System Component**<br>(c) Amity Universit<br>Unix Commands<br>Kernel<br>Compilers<br>H/W<br>Shell|



Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

46 

Aside from being a command interpreter and a user-to-kernel interface, the shell **Notes** has certain programming capabilities of its own. Programs known as shell programmes can be built using this feature. Shell scripts are the most common name for shell programmes. **Types of Shells** Shells come in a variety of shapes and sizes. A few of them are described in this article. **The Bourne Shell (sh)** The Bourne shell, also known as “sh,” was one of the first shells for Unix systems, developed by Stephen Bourne at AT&T’s Bell Labs in 1977. Because of its lengthy history of use, it is well-known among software engineers. Input and output redirection, shell scripting with string and numeric variables, condition testing, and looping are all included. Bash shell: The success of sh prompted programmers to create a shell that was compatible with it but improved in various ways. The sh shell is still available on Linux computers, but “bash” (the “Bourne-again Shell,” based on sh) has become the new standard. Bash’s ability to run sh shell programmes unaltered is one of its most appealing features. Shell scripts are complicated sequences of instructions that automate programming and maintenance tasks; the ability to reuse these scripts saves time for programmers. Command completion and a command history are features not included in the original Bourne shell. **The C shell (csh)** This shell was created at UCB as part of the BSD release by Bill Joy. The C shell gets its name from the fact that its syntax and usage are remarkably similar to that of the C computer language. Unfortunately, not all PCs have this shell installed. The Bourne shell does not support shell scripts written in the C shell. The ability to execute programmes in the background is one of the key advantages of the C shell over the Bourne shell. Under Linux, a free version of this shell named tcsh is available. **The Korn shell (ksh)** David Korn of AT&T Bell Labs invented this shell. It’s basically based on the Bourne shell. It also incorporates some of the C shell’s features. It is currently one of the most extensively used shells. It can run Bourne shell scripts straight out of the box. The public-domain Korn shell (pdksh) is one of its versions that is free with Linux. The shell of Bourne-Again (bash) B Fox and C Ramey of the Free Software Foundation created this shell. This shell is the default shell on some Linux operating system variations. It’s evident that this is a freeware shell. **1.3.4  Introduction of Basic System Calls** A system call is the method through which a computer programme asks a service from the kernel of the operating system on which it is running. A system call is a method of interacting with the operating system via programmes. When a computer software makes a request to the kernel of the operating system, it is called a system call. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

47 

The operating system’s services are provided to user programmes via the **Notes** Application Program Interface (API). It acts as a link between a process and the operating system, allowing user-level programmes to request operating system services. The kernel system can only be accessed using system calls. System calls are required for any programmes that use resources. Because the kernel maintains all system resources in UNIX, any user application request for access to a system resource must be sent to kernel code. User processes must not have access to kernel code for security reasons. User processes can use the UNIX operating system’s function calls, often known as system calls, to activate the execution of kernel code. As a result, the system call interface allows access to the UNIX kernel. Create and terminate processes, create, delete, read and write files, manage directories, and execute input and output are just a few of the functions provided by system calls. Nearly half of the approximately 64 system calls in System V are used frequently. The set of internal algorithms that implement system calls makes up the kernel body. About 100 system calls are defined by POSIX (Portable Operating System Interface for UNIX, IEEE). POSIX-compliant programmes can easily be transferred from one hardware system to another. Although POSIX was founded on UNIX operating system services, it was written in such a way that it could be implemented by other operating systems. Some of the POSIX system calls are listed in the table below. Calling a system in Linux entails shifting control from unprivileged user mode to privileged kernel mode; the specifics of this transfer vary by architecture. The libraries are in charge of gathering system-call arguments and, if necessary, organising them in the particular format required to make the system call. The majority of system calls are classified into five categories: ● Process Control ● File Management ● Device Management ● Information Maintenance ● Communication Management Process Device Control Management System Calls Information Communication 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

48 

**Process Control:** This system performs tasks such as process generation, process termination, and so on. Fork(), exit(), and exec() are examples of Linux system calls. **fork()** ● The fork() system call creates a new process. ● With fork(), you can establish a new process without running a new programme; the new sub-process just continues to run the same programme that the original (parent) process was running. ● Under process management, it is one of the most often utilised system calls. **exit()** ● A program’s execution is terminated using the exit() system call. ● After the exit() system call, the operating system reclaims resources used by the process. **exec()** ● Following a call to exec, a new programme will begin to run () ● It is not necessary to create a new process before running a new programme; any process can call exec() at any time. The currently running application is terminated instantly, and the new programme begins to operate inside the context of the existing process. **File Management:** File manipulation tasks like as creating, reading, and writing are handled by file management system calls. open(), read(), write(), and close() are the Linux System calls in this case (). **open():** ● It’s the file-opening system call. ● This system call only opens the file; to do activities like read and write, we must use a different system call. **read():** 

# **Notes** 

- The file is opened in reading mode with this system call. 

- With this system call, we are unable to change the files. 

- The read() system call can be used by several processes on the same file at the same time. 

#### **write():** 

- The file is opened in writing mode using this system call. 

- With this system function, we can edit the files. 

- The write() system call cannot be used by several processes on the same file at the same time. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

49 

**close(): Notes** ● This system call closes the file that has been opened. **Device Management:** Device management is responsible for device manipulation such as reading from and writing to device buffers. The ioctl system call in Linux is used for this (). **ioctl():** ● ioctl() stands for Input and Output Control. ● ioctl is a system call that can be used to perform device-specific input/output operations and other operations that aren’t supported by standard system calls. **Information Maintenance:** It manages data and its transit between the operating system and the user software. Furthermore, the operating system stores information about all of its activities, and system calls are used to access this data. getpid(), alarm(), and sleep() are some of the system methods that fall under this category (). **getpid():** ● Get the Process ID is what getpid stands for. ● The getpid() function should return the calling process’s process ID. ● The getpid() function must always return true, and there is no return value set aside to signify an error. **alarm():** ● This system call activates an alarm clock for the delivery of a signal when it is required. ● It coordinates the delivery of a signal to the calling procedure. **sleep():** ● This System call pauses the current process’s execution for a specified amount of time. ● During this time, another process is given the opportunity to run. **Communication:** These system calls are designed specifically for inter-process communication. For inter-process communication, two models are utilised. ● Message Passing (processes exchange messages with one another). ● Shared memory (processes share memory region to communicate). The system calls under this are pipe() , shmget() ,mmap(). **pipe():** ● Pipe() is a system call that allows Linux processes to interact with one another. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

50 

● It is mostly used for communication between processes. **Notes** ● To open file descriptors, use the pipe() system function. **shmget():** ● Shared memory segment is abbreviated as shmget. ● It’s primarily utilised in shared memory communication. ● This system call is used to connect with the process by accessing the shared memory and messages. **mmap():** ● To map or unmap files or devices into memory, use this function call. ● The mmap() system call is in charge of mapping the contents of a file to the process’ virtual memory area. **Services Provided by System Calls:** ● Process creation and management ● Main memory management ● File Access, Directory and File system management ● Device handling(I/O) ● Protection ● Networking, etc. Because the UNIX kernel does not contain many functions that are part of the “kernel” in other operating systems, such as compiler and editor functions, which are user-level programmes in the UNIX operating system, the UNIX kernel does not contain many functions that are part of the “kernel” in other operating systems. When a process makes a system call, the process’s execution mode switches from user to kernel mode. At that point, the operating system runs and tries to fulfil the user’s request, failing and returning an error code. Even if no user process requests system services, the UNIX operating system nevertheless performs accounting tasks connected to the user process, such as process scheduling, memory management, and so on. The following are the distinctions between the two modes: ● User-mode processes can access their own instructions and data, but kernel instructions and data are not accessible. Kernel-mode processes, on the other hand, have access to both kernel and user addresses. Assume that a process’ virtual memory address space is partitioned into addresses that can only be accessed in kernel mode and addresses that can be accessed in either mode. ● Some computer instructions can only be run in kernel mode (for example, to change the processor status register), and when run in user mode, they fail. The changeover between kernel and user modes is frequently supported by the hardware system. The kernel operates on behalf of a user process, regardless of which of the two modes the system is in. The kernel is not a separate collection of processes that operate in parallel with user processes; instead, it is integrated into each user process. In other words, system calls allow processes to perform actions that would otherwise be prohibited. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

51 

**Summary Notes** ● Unix was seen as a system for the most technically skilled users who didn’t care about aesthetics or user friendliness. Unix has grown to meet the needs of numerous users, from the business environment to the home computer user. For example, several Unix varieties include extensive desktop environments, and every Macintosh sold today runs a version of Unix out of the box. ● The second generation of computer hardware was distinguished by the use of transistors rather than vacuum tubes as hardware components. ● An operating system is a piece of software that controls how computers work. The hardware must include necessary measures to ensure the computer system’s correct functioning and to prevent user programmes from interfering with the system’s proper operation. ● An operating system is a resource allocator. An issue on a computer system may necessitate the use of CPU time, memory, file storage, and other hardware and software resources. The operating system manages resources for programmes and users. To manage the computer system equitably and effectively, the operating system must select which requests for resources are allocated. ● A personal research project at first, UNIX has grown to play a major role in operating systems on a wide range of machines, from desktop microcomputers to massive mainframes. UNIX’s key advantages are its portability across numerous hardware platforms, vendor-independent networking, and robust application programming interface. ● UNIX’s adoption has not been hampered by its poor end-user interface. ● Users do not directly benefit from portability and API. However, end-users have already experienced significant savings in computing expenses when many suppliers offer the same operating system and software. ● Customers like UNIX now because it is cheap and adaptable, not because it has the best user interface. ● Multiprogramming’s success cleared the way for time-sharing, a new computer service delivery paradigm. Multiple terminals (up to 200) were connected to a central computer (hardwired or over telephone lines). Users “logged in” to the central system at their terminals. Invisible concurrency was made possible by multiprogramming. Users shared the system’s hardware, software, and storage space. ● This OS has four layers. It includes hardware, kernel, SCI (shell), application libraries/tools, utilities, etc. The kernel is in charge of the computer’s hardware. System calls connect the kernel and additional libraries. General functions and system calls make up these libraries. Shell is a unique app that connects the architecture’s other apps. ● The system utilities are command and control tools that specialise in one task (e.g., grep finds text inside files while wc counts the number of words, lines and bytes inside a file). Rather than creating a big monolithic application software, users can integrate multiple technologies. Daemons are server programmes that 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

52 



<!-- Start of picture text -->
Amity Directorate of Distance & Online Education<br><!-- End of picture text -->

perform remote network and administration operations (e.g., telnetd provides **Notes** remote login facilities, http serves web pages). ● This chapter introduced you to the UNIX System concepts of files and directories, as well as the basic commands that govern them. You learned to create, rename, and move files. After learning to list files in a directory, you learned to check their contents, search for files, and print files. ● The root of every UNIX system is a directory called /. In the example above, root contains a home subfolder. There are three subdirectories inside home, each for a separate user on the system. One of these subdirectories is for the user with the login name raf; it has two subdirectories (Email, Work) and a file (notes.august); and other subdirectories or files can be found in those folders (inbox, save, sent,final, save). ● The root of every UNIX system is a directory called /. In the example above, root contains a home subfolder. There are three subdirectories inside home, each for a separate user on the system. ● Command Summary Command Use Command Use Is List the contents of a locate Search for files by name directory cat Display a short file find Find files touch Create an empty file chmod Change file permissions pwd Show the present directory umask Set default file permissions cd Change present directory chown Change the owner of a file or directory mv Move a file or directory chgrp Change the group of a file or directory cp Copy a file or directory pg, more, Display a file less In Create a link head Display beginning of a file rm Remove a file or directory tail Display end of a file mkdir Make a directory lp/lpr Print a file rmdir Remove an empty directory Ipstat/lpq Check status of a print job file Get file information cancel/lprm Cancel a print job ● We can construct our own processes in addition to the built-in processes that are created automatically when the Unix system is booted. In addition, after their tasks are accomplished, the processes can be terminated to free up the resources they have accumulated. ● System resources such as memory, storage space, and CPU time are all consumed by processes. When multiple processes are executing at the same time, the kernel allocates system resources to one of them while keeping the others waiting. ● User mode is used to carry out user-related tasks. This mode runs the user’s commands, programmes, and utilities. Because they are simple processes, the code in user mode is protected by non-privileged mode. When a user process makes a system call to the operating system, or when an interrupt occurs during 

53 

**Unix Operating System and Shell Programming** 

- **Notes** 

timer, keyboard, or hard disc I/O, the operating system changes from user to kernel mode. 

   - System processes, which govern a computer’s system and resources, run in kernel mode. In this mode, you can allocate RAM and access hardware like printers and disc drives. These operations are crucial, and if not managed properly, can cause an operating system to malfunction. As a result, these processes are protected by privileged mode. 

- A process structure is a sophisticated set of data structures that offer all of the information needed by the operating system to manage and dispatch processes. To keep track of that process, it comprises of an address space and a collection of data structures in the kernel. The execution code, data, signal handlers, open files, and other items are all stored in the address space. 

- ● A shell is a command interpreter or processor. On successful boot, the shell displays a command line prompt (usually a $ or %) where the user can type any Unix command. The shell then parses the command, evaluates variables, replaces commands, understands metacharacters like * and?, and determines the PATH. This basic command line is then supplied to the kernel. 

- ● A system call is how a computer software requests the kernel of the operating system for help. System calls allow programmes to communicate with the operating system. A system call is made by a computer programme to the operating system kernel. The operating system’s services are given to user programmes via API. 

- ● User-mode processes can access their own instructions and data, but kernel instructions and data are not accessible. Kernel-mode processes, on the other hand, have access to both kernel and user addresses. Assume that a process’ virtual memory address space is partitioned into addresses that can only be accessed in kernel mode and addresses that can be accessed in either mode. Directory and file system management 

- System call program Service mkdir To create a new directory rmdir To remove an empty directory link To create a new entry and let it point to another entry in a directory 

- unlink To remove a directory entry mount To mount a special file system umount To dismount a special file system Miscellaneous 

- System call program Service chdir To change the working directory chmod To change a file's protection bits kill To send a signal to a process time To get the elapsed time since Jan. 1, 1970 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

54 



<!-- Start of picture text -->
Amity Directorate of Distance & Online Education<br><!-- End of picture text -->

Process management **Notes** System call program Service fork To create a child process identical to the parent waitpid To wait for a child to terminate execve To replace a process' core image exit To terminate process execution and return status File management System call program Service open To open a file for reading, writing or both close To close an open file read To read data from a file into a buffer write To write data from a buffer into a file lseek To move the file pointer stat To get a file's status information ● A system call is a method that allows a process to communicate with the operating system. It’s the method by which a computer programme requests a service from the operating system’s kernel. **Glossary** ● OS: Operating System ● CPU: Central Processing Unit ● I/O: Input/Output ● CTSS: Compatible Time Sharing System ● HASP: Houston Automatic Spooling ● RTOS: Real Time Operating System ● DOS:Disk Operating System ● GUI: Graphical User Interface ● ACM: Association for Computing Machinery ● BSD: Berkeley Software Distribution ● API: Application Programme Interface ● NFS: Network File System ● Process Management: Process management will handle resource allocation in the CPU, RAM, and services, to name a few things. ● File Management: File management include keeping track of all the data in files that the process requires, as well as interfacing with devices and controlling data flow. ● Sh: Bourne ● Krn: Korn ● csh: C shell 

55 

|**Unix Operating System and Shell Programming**|
|---|



|●<br>|Pathname: This form of name is referred to as a pathname since it is a list of<br>the directories you pass through on your way to the file. The path across the file<br>system begins at root (/), and slashes separate the names of directories and files<br>in a pathname.<br>|**Notes**<br>ne|
|---|---|---|
|●<br>|RAM: Random Access Memory<br>||
|●<br>|PID: Process Identification<br>||
|●<br>|PCB: Process Control Block<br>||
|●<br>|UID: User identifier<br>||
|●<br>|GID: Group id<br>||
|●<br>|Program counter: It saves the address of the next instruction that this process will<br>execute.<br>||
|●<br>|CPU registers: It facilitates the start of the process by utilising general-purpose<br>and other registers.<br>ty||
|●<br>|CPU scheduling information: It includes an algorithm for determining the process’s<br>scheduling.<br>si||
|●<br>|Memory-management information: It keeps track of how much memory is utilised<br>and released by the process.<br>r||
|●<br>|Accounting information: It keeps track of things like process counts, job numbers,<br>and CPU usage.<br>e||
|●<br>|I/O status information: It keeps track of things like the list of I/O devices and the<br>status of the process’s open files.<br>iv||
|●<br>|POSIX: Portable Operating System Interface for UNIX<br>||
|●<br>|fork(): The fork() system call creates a new process.<br>||
|●<br>|exit(): A program’s execution is terminated using the exit() system call.<br>||
|●<br>**Ch**<br>1.<br>2.<br>(|exec(): Following a call to exec, a new programme will begin to run ()<br>**eck Your Understanding**<br>What was the active component First generation computer?<br>a. Vacuum Tube<br>b. Transistor<br>c.<br>ICs<br>d. None of the above<br>This unix operating system has a _ _ _ _ _ _ _layered design.<br>a. Three<br>b. Five<br>c.<br>Four<br>d. None of the above<br>c) Amity||



Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

56 

|**Notes**<br>|3.<br>The UNIX operating system is a:<br>a. Multi-User System<br>e|
|---|---|
||b. Multi-Tasking System<br>|
||c.<br>Both a and b<br>i|
||d. None of the above<br>4.<br>Linus Torvalds, a Finnish student, founded Linux in:<br>nl|
||a. 1991<br>|
||b. 1990<br>|
||c.<br>1992<br>|
||d. 1989<br>|
||5.<br>On the UNIX System, a _ _ _ _ _ _ _ is the most fundamental structure for storing<br>data.<br>ty|
||a. Directory<br>|
||b. File<br>|
||c.<br>Path<br>|
||d. None of the above<br>|
||6.<br>This unix operating system has a _ _ _ _ _ _ _layered design.<br>|
||a. Three<br>|
||b. Five<br>|
||c.<br>Four<br>|
||d. None of the above<br>|
||7.<br>The internal representation of a file in the UNIX kernel is provided by an _ _ _ _ _ _.<br>|
||a. inode<br>|
||b. node<br>|
||c.<br>mnode<br>|
||d. tnode<br>|
||8.<br>The minimal block size for a file system in 4.2BSD is _ _ _ _ _ , files with as few as<br>232 bytes will only employ double indirection, not triple.<br>|
||a. 2K<br>|
||b. 1K<br>|
||c.<br>3K<br>|
||d. 4K<br>|
||9.<br>Process _ _ _ _ _ _ is part of the kernel and serves as a scheduling mechanism (or<br>|
||swapper).<br>|
|(|a. 0<br>|
|Amity Directorate of<br>|Distance & Online Education<br>|



|**Uni**<br>|**x Operating System and Shell Programming**<br>57<br>|
|---|---|
||**Notes**<br>b. 1<br>c.<br>2<br>e|
||d. 0.5<br>|
|10.<br>|In the kernel running state, a process can also terminate by moving to the _ _ _ _ _<br>_ _ _ state.<br>li|
||a. Zombie<br>|
||b. Running<br>|
||c.<br>Waiting<br>|
||d. None of the above<br>|
|11.<br>|open(), read(), write(), and close() are the Linux System calls comes under<br>.<br>y|
||____________<br>a. File Management<br>t|
||b. Communication<br>|
||c.<br>Information Maintenance<br>|
||d. Process Control<br>|
|12.<br>|The Bourne shell, also known as  _______.<br>|
||a. csh<br>|
||b. sh<br>|
||c.<br>ksh<br>|
||d. pkdsh<br>|
|**Ex**<br>|**ercise**<br>|
|1.<br>2.<br>3.<br>4.<br>5.<br>6.<br>|Define OS.<br>Define the history of Unix.<br>Explore UNIX Family.<br>Explain Unix system layered architecture.<br>Define Unix file system.<br>Define Unix paths.<br>ity U|
|7.<br>8.<br>9.<br>10. i<br>11.<br>12. i<br>**Lea**<br>1.<br>(|Elaborate UNIX file system structure.<br>Define the concept of Inode.<br>Define the basic concept of process.<br>Define the process state diagram.<br>Explain the different types of Shells.<br>Define basic system calls.<br>**rning Activities**<br>Which according to you is the best in OS in 2022 and why?<br>c) Am|



Amity Directorate of Distance & Online Education 

58 

**Unix Operating System and Shell Programming** 

2. What are the differences you find between windows file system and a Unix file 

**Notes** system? 

3. Explain different types of shell command. **Check Your Understanding - Answers** 1. a 2. c 3. c 4. a 5. b 6. c 7. a 8. d 9. a 10. a 11. a 12. b 

**Further Readings and Bibliography:** 1. The Linux Command Line: A Complete Introduction, William E. Shotts Jr. and William E. Shotts, Jr. 

2. The Linux Programming Interface, Michael Kerrisk 3. Linux for Beginners, Jason Cannon 4. Understanding the Linux Kernel, Daniel Pierre Bovet and Marco Cesati 5. Linux System Programming, Robert Love 6. Linux Device Drivers, Alessandro Rubini, Greg Kroah-Hartman, and Jonathan Corbet 

7. UNIX Filesystems: Evolution, Design, and Implementation, Steve D. Pate 8. Tru64 Unix file system administration handbook, Steven Hancock 9. Linux Device Drivers, Alessandro Rubini, Greg Kroah-Hartman, and Jonathan Corbet 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

59 

**Module - II: Unix Commands Notes Learning Objectives: At the end of this module, you will be able to understand:** ● Telnet Connect through Login Account, Password, Logout ● Internal and External Commands ● Shell, Current Working Directory, Referring to Home Directories ● Commands to Move Around by Path Concept, Creating New Directories ● Creating Files – touch, cat ● Copying Files; Moving Files, Deleting Files and Directories ● View File - cat, more, pg, less ● head, tail, Cal, banner, file, wc, sort, cut, grep, cmp, comm., diff, expr, bc, exit ● Getting Online Help; Manual Pages ● Meta Characters, Wildcards, Listing Files and Hidden Files ● Introduction to Redirection ● Redirecting Input ● Redirecting Output and Error ● Concept of User and Group Permissions and Its Dependencies ● Changing, Setting Permissions ● Changing Permissions ● File Links and Types of Links ● ln Command ● Concept of Jobs and Process, Process ID; Foreground and Background Jobs ● Suspend and Interrupt a Process ● Killing Jobs ● Changing Password, Exit **Introduction** Your system administrator must create a UNIX account for you before you may use it. Consider this account to be your office—where it’s you’ll be in the UNIX world. Other users may be working on the same system as you. There will be a network of UNIX machines at numerous locations. You may need to know the hostname (name) of the computer that has your account in addition to your account name. Types of Unix files – The UNIX files system contains several different types of files: 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

60 



<!-- Start of picture text -->
Notes<br>1.<br>●<br>●<br>●<br>●<br>●<br>(c) Ami<br><!-- End of picture text -->

1. Ordinary files: A system file that contains data, text, or programme instructions is known as an ordinary file. 

   - Used to keep track of your data, such as text you’ve written or an image 

      - you’ve created. This is the type of file you’re most likely to encounter. 

   - It’s always inside/under a directory file. 

   - There are no additional files in this folder. 

   - This type of file is indicated by the “-” sign in ls -l’s long-format output. 

2.  Directories: Both special and conventional files are stored in directories. Users acquainted with Windows or Mac OS will recognise UNIX directories as folders. Every file and subdirectory that it contains has its own entry in a directory file. If a directory contains ten files, the directory will contain ten entries. There are two parts to each entry. 

   - (1)  The Filename 

   - (2)  A unique identification number for the file or directory (called the inode number) 

         - Never include “actual” information that you would use in your business (such as text). Basically, it is just used to organise files. 



<!-- Start of picture text -->
The root directory (called /) at the top of the tree is the source of all files.<br><!-- End of picture text -->

   - This type of file is indicated by the “d” symbol in the long-format output of ls –l. 

3.  Special Files: Used to represent a genuine physical device that performs input/output (I/O) tasks, such as a printer, tape drive, or terminal. On UNIX and Linux systems, device or special files are used for device Input/Output (I/O). They appear in a file system in the same way that a regular file or directory does. 



<!-- Start of picture text -->
For each device on UNIX systems, there are two types of special files: character<br>special files and block special files:<br><!-- End of picture text -->

- Data is sent one character at a time when a character special file is used for device Input/Output(I/O). Raw device access is the term for this form of access. 



<!-- Start of picture text -->
Amity Directorate of Distance & Online Education<br><!-- End of picture text -->

Classification of Unix File System : Ordinary Files Directories Special Files → Pipes → Sockets → Symbolic Links Ordinary files: A system file that contains data, text, or programme instructions is known as an ordinary file. Used to keep track of your data, such as text you’ve written or an image you’ve created. This is the type of file you’re most likely to encounter. It’s always inside/under a directory file. There are no additional files in this folder. This type of file is indicated by the “-” sign in ls -l’s long-format output. 2.  Directories: Both special and conventional files are stored in directories. Users acquainted with Windows or Mac OS will recognise UNIX directories as folders. Every file and subdirectory that it contains has its own entry in a directory file. If a directory contains ten files, the directory will contain ten entries. There are two parts (1)  The Filename (2)  A unique identification number for the file or directory (called the inode number) The hierarchical tree’s branching points. It’s a tool for organising groupings of files. Ordinary files, special files, and additional directories may be present. Never include “actual” information that you would use in your business (such as text). Basically, it is just used to organise files. 

61 

**Unix Operating System and Shell Programming** 

   - **Notes** 

- Data is sent in huge fixed-size blocks when a block special file is used for device Input/Output(I/O). Block device access is the name for this type of access. 

It’s one character at a time for terminal devices. Raw access, on the other hand for disc devices involves reading or writing in large chunks of data – blocks – that are inherent to your disc. 

   - In long-format output of ls -l, character special files are marked by the “c” symbol. 

   - In long-format output of ls -l, block special files are marked by the “b” symbol. 

4.  Pipes: UNIX allows you to use pipes to connect commands. The pipe serves as a temporary file that stores data from one command until it is read by another. A Unix pipe allows data to travel in just one direction. The first command sequence’s output or result is used as the input for the second command sequence. To build a pipe, place a vertical bar (|) between two commands on the command line. For instance, who | wc -l 

pipe allows data to travel in just one direction. The first command sequence’s output or result is used as the input for the second command sequence. To build a pipe, place a vertical bar (|) between two commands on the command line. For instance, who | wc -l The “p” symbol is used to indicate named pipes in the long-format output of ls –l. 5.  Sockets – UNIX allows you to use pipes to connect commands. The pipe serves as a temporary file that stores data from one command until it is read by another. A Unix pipe allows data to travel in just one direction. The first command sequence’s output or result is used as the input for the second command sequence. To build a pipe, place a vertical bar (|) between two commands on the command line. For instance, who | wc -l The “p” symbol is used to indicate named pipes in the long-format output of ls –l. 6.  Symbolic Link: A symbolic link is a file system reference that points to another file. Soft link is another name for a symbolic link. It includes a written representation of the path to the file it refers to. The symbolic link appears to have its own name to the end user, but when you try to read or write data to it, it will instead refer you to the file it points to. The data file would remain even if the soft link was removed. The symbolic file will not function properly if the source file is deleted or moved to a new location. Symbolic links are denoted by the “l” symbol (a lower case L) in the long-format output of ls –l. Special files with file descriptors 0, 1, and 2 are used for these communication routes. Standard I/O refers to the combination of these three files. Figure: Standard I/O shows a model of the standard I/O. Standard I/main O’s goal is to allow every software to accept input from any source and write output to any target or destination. A system like this has a number of benefits. For example, the user can build and create programmes without having to worry about the input and output variances. The input can originate from a disc file, the keyboard, or another application (command) via a pipe, as shown in Figure: Standard I/O. Through a pipe, the output can be sent to any of the following destinations: a disc file, the display screen, or another application (command). When a programme or command is started, the shell immediately opens and attaches all three standard I/O files to the command programmes. The shell sets the keyboard as the default input and the display screen 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

62 



<!-- Start of picture text -->
Amity Directorate of Distance & Online Education<br><!-- End of picture text -->

as the default output by default. By default, the standard error is also connected to the **Notes** display screen. It’s worth noting that not all commands make use of standard input and output. rmdir, mkdir, cp, mv, and other commands for example, do not use standard I/O. file standard standard file input output www Command mwn keyboard display pipe pipe **Figure: Standard I/O** There are three types of users in the system. The user is the first. The person who generated the file is usually the system user. At any time, the user has complete power over restricting or allowing access to the file. In addition to individual file ownership, one or more system users might collectively own the file, which is known as group ownership. If the user belongs to the group of system users who are allowed to access the file, a system user who is not the file owner can access it. The other user, who is neither the owner nor a member of the group, is the final type of system users. As a result, there are three types of users in the system: ● The system user that generated the file is referred to as the user and is also referred to as the owner. ● One or more users who can access the file as a group are referred to as a group. ● Other refers to any of the system’s other users. For system usage, there are many permissions. Users having read access on the system can read the contents of an ordinary file, but users with write permission can write in and change the contents of a file. To delete a file with the rm command, you must have written permission. Access mode Ordinary file Directory file Read Allows examination of file contents Allows listing of files within the directory Write Allows changing of contents of the file Allows creation of new files and removal of old ones Execute Allows execution of the file as a command Allows searching of the directory **Figure: Access modes and permissions** The long listing command can be used to see the permissions of a file or directory. The extensive listing of file mce1 is shown in the example below. **Example** $ ls –l mce1 

**Unix Operating System and Shell Programming** 

63 

The long directory listing for the ordinary file mce1 is requested in this sentence. **Notes** It’s possible that we’ll get the following result: -rw-rw-rw- 1 chirag it 120 Mar 15 12:20 mce1 ← ↑ ↑ File type Permissions Links Owner Group Size Date and time filename of last modification **Figure: Output of the long listing command for the file mce1** It is an ordinary file, as indicated by the dash (-) in the file type field. The access permissions field specifies the different types of access permissions that have been given. The number 1 denotes that this file has only one link from the directory, implying that it has only one name. The owner’s name is Amit; the group name that has access to this file is mce1; the file size is 120; the date and time the file was last modified is Mar 15 12:20; and the filename is mce1. We’ve seen that the long listing displays the rights for all three system users— User, Group, and Other—along with other details like the file’s (or directory’s) name, size, date, and last access time. Assume that the file mce1 has the following permissions: r w x r - x r - - 1 Amit it 120 Mar 15 12:20 mce1 The User’s permissions are represented by the first three characters, r, w, and x. The permissions for Group members are then listed. The permissions for the other member are represented by the last three characters. The aforementioned output indicates that the User has all three permissions for the file mce1: r w x (read, write, and execute). The permissions r – x indicate that the file mce1 has read and execute access for the members of the Group. A hyphen represents the absence of permission (-). For the file mce1, the other users have only r, or read permission. Assume the following permissions for the file mce1: The permissions for the file mce1 show that the User has r - x, or read and execute permissions. The Group members have - - x, which means they can only execute the file, while the Other members have no permission (- - ), which means they can’t read, write, or execute the file mce1. When the source of the link (what is being linked to) is moved or withdrawn, these links act differently. Symbolic links are not changed (they simply carry a string that is the target’s path name); hard links, on the other hand, always refer to the source, regardless of whether it is moved or eliminated. Let’s say we have the file a.txt. If we make a hard link to a file and subsequently remove it, we can still use the hard link to access the file. However, if we make a soft link to a file and then remove it, we won’t be able to access it through the soft link, and the soft link will become dangling. Hard links, on the other hand, raise a location’s reference count, whereas soft links serve as a shortcut (like in Windows). In UNIX, a link is a pointer to a file. Links in UNIX are pointers that point to a file or directory, just like in any other computer language. Creating links is a type of shortcut 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

64 



<!-- Start of picture text -->
Amity Directorate of Distance & Online Education<br><!-- End of picture text -->

for getting to a file. Multiple file names might lead to the same file in different locations **Notes** thanks to links. There are two kinds of links: one that connects two points and the other that connects two points ● Symbolic links or soft links ● Hard links **2.1 Work on Unix Terminal** A terminal or a window is used by each user to communicate with the computer. You must first connect to the UNIX computer in order to enter the UNIX environment. (You might already have a terminal connected to the computer.) After that, you log in to your UNIX account and start a session. Logging in accomplishes two goals: it determines which user is currently in a session and it informs the computer that you are ready to work. You log out—and, if required, unplug from the UNIX computer—once you’ve finished working. **2.1.1 Telnet Connect through Login Account, Password, Logout** When working on a Unix system, the initial step is to log in or identify ourselves with the system. The administrator should provide us with a user ID and password so that we may log in to the system. When a new user is added to the system, the user ID and password (along with other information) are assigned. We are requested to log in as soon as we turn on the Unix system. Login appears as the login prompt. We enter the user ID at the login box (a unique login name provided by the administrator). We are requested for a password after entering the user ID. The password you enter is encrypted and appears as a string of asterisk symbols in the format shown below. **Example** login: Amit password: ***** Note: One of the main security features of the UNIX operating system is the displaying of asterisks while typing the password and storing the actual password in an encrypted format (also known as the hash of the password) in the /etc/shadow file that can be accessed only by the root. In case the user ID or password is wrongly entered, we get the following error message: Login incorrect **login:** This notification advises the user that either the user ID or password has been entered incorrectly, prompting them to try again. 

**Unix Operating System and Shell Programming** 

65 

**Notes** 

We will be able to log in to the Unix system and navigate to our home directory, which contains our personal files and settings, if the user ID and password are right. Along with the shell prompt, a notice indicating when we last logged in is displayed: 

Last login: Fri Dec 15 10:30:05 on ttys17 

The date, time, and terminal from which we last signed in are displayed in this message. The normal Unix shell prompt appears after the message, allowing us to write and execute Unix commands. The dollar sign ($) is the default Unix prompt for the Bourne, Bash, and Korn shells. The percentage sign is the prompt in C and tcsh shells ( $ ). 

You’re probably wondering who the administrator is. Let’s have a look at what this phrase means. 

phrase means. **System Administrator** A system administrator is someone who is in charge of configuring and maintaining the Unix operating system. He or she is in charge of ensuring that the Unix system runs smoothly and that the system’s resources are used to their full potential. The system administrator’s responsibilities include the following: ● Set up and maintain user accounts ● Monitor access and privileges and set up security policies ● Monitor system performance and ensure proper utilization of resources ● Install and upgrade software whenever desired ● Take backup at regular intervals and restore systems in case of a crash ● Perform proper starting and shutting down of systems **exit: Exiting** To log out of a Unix system, exit from a shell, or quit from a shell script, use the exit command. Exiting the syntax Exit as an example Ctrl-d is a shortcut that is used to log out of the Unix shell. Before closing the Unix system, ensure sure that all open files have been saved and closed; otherwise, they may become corrupted. When we exit the shell, the presently executing process or command is usually stopped automatically. We should use the nohup command to perform the task in the background even after exiting the terminal. Make sure you see the login prompt before you leave your terminal, signalling that you have successfully logged out. If you have any unresolved processes, the Unix system will not allow you to log off until you resolve them. Other commands, such as “logout” or even “bye,” may be recognised by some shells to log you out. Before you log out, it’s a good idea to clear the display so that the next user doesn’t see a screen full of information about you, your work, or your user account. You can use your keyboard to type the command clear right before you log out, or you can press the return key until all the information is scrolled off the screen. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming Example-1:** To logout from current user session: $ logout output: no output on screen, current user session will be logged out. **2.1.2 Internal and External Commands** One-line statements that operate on the specified operands to accomplish some actions are referred to as commands. Each command comes with a set of options that enhance the command’s functionality. These choices allow the user to control the command and have it performed the desired action. The options are usually prefixed with a hyphen (-), and a command can have many options. These commands include, among other things, listing files and directories, creating new directories, altering directories, removing directories, creating files, examining file content, copying, renaming, and deleting files, viewing system date and time, and knowing the list of logged-in users. When dealing with the Unix operating system, the user performs relatively basic activities. Unix commands are classified into two categories: basic and advanced. **Internal Commands** Internal commands are a set of built-in commands that come with the shell. Some of them, like cd and echo, don’t create a process and are instead run directly by the shell. These commands are included in the shell and do not need to be downloaded separately. **External Commands** Unix utilities and programmes like cat and ls are examples of external commands. These commands are separated into independent files and stored in various locations. The /bin directory contains regularly used user commands, while the /etc directory contains commands that are only used by system administrators. The basic Unix commands passwd, ls, mkdir, cd, rmdir, pwd, uname, touch, cat, cp, rm, mv, ln, unlink, tput, who, finger, date, cal, echo, bc, globbing, and exit, as well as 

66 

# **Notes** 

The basic Unix commands passwd, ls, mkdir, cd, rmdir, pwd, uname, touch, cat, cp, rm, mv, ln, unlink, tput, who, finger, date, cal, echo, bc, globbing, and exit, as well as certain line-continuation characters, will be covered in the following sections. 

If you’re familiar with UNIX commands, you’ve probably heard of the ls command. Because ls is a separate programme or file in the /bin directory (or /usr/bin), it is referred to as an external command. This indicates that the ls command is not built into the shell and is instead found in a separate file. To put it another way, the ls command will be found in /bin when you type it in. The majority of commands are external in nature, but there are a few that aren’t really located anyplace and aren’t generally performed even if they’re in one of PATH’s directories. Take for example, the echo command: 

$type echo 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

67 

**Notes** 

echo is a shell built-in. 

Echo isn’t an external command in the sense that the shell won’t look for it in its PATH (even if it’s in /bin) when you type it. Rather, it will use its own set of built-in commands that aren’t saved as distinct files to execute it. Internal commands refer to the built-in commands, of which echo is one. 

You may have noticed that the shell is the one who does all of these tasks. When a user logs in, this application begins to run and ends when the user logs out. The shell differs from other external commands in that it has its own set of internal commands. If a command exists both as an internal shell command and as an external command (in / bin or /usr/bib), the shell will prioritise its own internal command of the same name. 

This is also true with echo, which can be located in /bin but is rarely used since the shell ensures that the internal echo command has precedence over the external echo command. Now we’ll go over the internal and external commands in greater detail. 

This is also true with echo, which can be located in /bin but is rarely used since the shell ensures that the internal echo command has precedence over the external echo command. Now we’ll go over the internal and external commands in greater detail. **Getting the list of Internal Commands** If you are using bash shell you can get the list of shell built-in commands with help command: $help // this will list all the shell built-in commands // How to find out whether a command is internal or external? Additionally, you can use type command: to learn more about a specific command, such as whether it is internal or external. $type cat cat is /bin/cat //specifying that cat is external type// $type cd cd is a shell builtin //specifying that cd is internal type// **Internal vs External** The question of when to use which command (internal or external) is moot because the user chooses a command based on the requirements of the problem he wants to address. The main difference between internal and external commands is that internal commands are much faster than external commands because external instructions require the shell to hunt for the path. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

68 

You can avoid using external in some circumstances by using internal instead. For **Notes** example, if you need to add two numbers, you can do so as: //use of internal command let for addition// $let c=a+b instead of using: //use of external command expr for addition// $c=`expr $a+$b` In this scenario, using let, which is a shell built-in command, will be a better option than using expr, which is an external command, because let is a shell built-in command. **2.1.3 Shell, Current Working Directory, Referring to Home Directories** In some shell scripts, the user may need to get the current working directory. Using the pwd command or the PWD environment variable, you can simply accomplish this. To get the current working directory, you can use the built-in shell command pwd or the shell variable $PWD. We’ll look at how to use both of them in the following sections. $ pwd /home/ubuntu $ echo $PWD /home/ubuntu To demonstrate the two methods for getting the current directory, let’s write a shell script. **1. Create Shell Script** To generate a blank shell script, open a terminal and type the following command. $ sudo vi current_dir.sh **2. Get Current Directory** To your Shell Script, add the following lines. !/bin/sh echo “current directory using pwd command” echo $(pwd) echo “current directory using PWD variable” echo $PWD 

Amity Directorate of Distance & Online Education 

69 

**Unix Operating System and Shell Programming** 

**Notes** 

echo “previous working directory using OLDPWD variable” 

echo $OLDPWD 

The file should be saved and closed. We specify the shell script execution environment in the above code. The pwd command is then used to display the current path. The PWD shell variable is then used to display the current working directory. Finally, we use the OLDPWD shell variable to display the old working directory. 

#### **3. Make Shell Script Executable** 

Run the following command to make it executable. 

$ sudochmod +x current_dir.sh 

**4. Run shell script** To check the output, run the shell script. $ ./current_dir.sh current directory using pwd command /home/ubuntu current directory using PWD variable /home/ubuntu previous working directory using OLDPWD variable /etc/data To retrieve more path values, you can save the result of either of these instructions in a variable and attach strings to it. Here’s an illustration: #!/bin/sh path =$PWD echo $PWD #/home/ubuntu subpath=”/data” new_path = $path$subpath #/home/ubuntu/data echo $new_path #/home/ubuntu/data **Home Directories** The Linux home directory is a collection of individual files for a certain user of the system. The login directory is another name for it. After signing into a Linux machine, here is the first place you’ll see. For each user in the directory, it is automatically generated as “/home.” It is a normal root directory subdirectory. All other directories, subdirectories, and files on the system are located under the root directory. A forward slash (/) is used to indicate it. Except for root, the home directory can be thought of as a personal working space for all users. Every user has his or her own directory. Two users named ‘jtp1’ and 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

70 

‘jtp2’ for example, will have folders named “/home/jtp1” and “/home/jtp2.” Under their **Notes** directory files, these users will have full access. Only the root (administrative) user’s home directory is stored in a different place by default. The root user’s path is ‘/root/’, and it has complete power over all directories and files. **How to find the Home Directory?** The home directory can be accessed and returned to in a variety of ways. cd, pwd, mkdir, pwd, ls, and rmdir are all useful commands for working with directories. Open the files application and select the Home option from the left side menu to access the home directory graphically. Consider the following illustration: Home Q Recent Home Akash Desktop Directory Documents Desktop D Documents Downloads Downloads eclipse eclipseeclipseinstaller workspace d Music Pictures mail Music pico Pictures Videos 1 Trash + Other Locations project Public Python Python3.8.0 sample snap Templates Videos We can look over our home directory here. In most cases, our terminal starts with the user’s personal directory. Use the cd command to move directories to your home directory: cd /home The command above will change the current directory to home. Use the ls command to view the contents of your home directory: ls Consider the below output: javatpoint@javatpoint-Inspiron-3542:~$ cd /home javatpoint@javatpoint-Inspiron-3542:/home$ ls javatpoint By using the cd command without any arguments, we can return to our home directory. From any directory we are working on, it will return us to our home directory. Follow these steps to put it into action: 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

71 



<!-- Start of picture text -->
cd<br>Notes<br>Consider the below output:<br>javatpoint@javatpoint-Inspiron-3542:~/Directory/files$ cd<br>javatpoint@javatpoint-Inspiron-3542:~$<br>From the above output, we were in /Directory/files, by executing only cd command,<br>we reached to our home directory. We can use the “cd ~ or cd $HOME” commands as<br>well, to do the same. Consider the below commands:<br>cd ~<br>cd $Home<br>Execute the pwd command as follows to see the current working directory:<br>Pwd<br>Consider the below output:<br>javatpoint@javatpoint-Inspiron-3542:/home$ pwd<br>/home<br>Execute the mkdir command as follows to create a directory within a directory:<br>mkdir<directory name><br>Output<br>javatpoint@javatpoint-Inspiron-3542:~$ mkdir new_dir<br>javatpoint@javatpoint-Inspiron-3542:~$ ls<br>a Directory hello.c new_dir sample<br>Akash Documents hello.i pico snap<br>a.out Downloads hello.o Pictures Templates<br>composer.phar eclipse hello.s project Test.txt<br>Demo.sh eclipse-installer index.html Pubiic Videos<br>Demo.txt~ eclipse-workspace mail Python<br>Desktop examples.desktop Music Python-3.8.0<br>We generated a directory named ‘new dir’ from the preceding output and displayed<br>it using the ls command.<br>We can also delete a directory. Execute the rmdir command as follows to remove a<br>directory:<br>rmdir<directory name><br>Output<br>javatpoint@javatpoint-Inspiron-3542:~$ rmdir new_dir<br>javatpoint@javatpoint-Inspiron-3542:~$ ls<br>a Directory hello.c pico snap<br>Akash Documents hello.i Pictures Templates<br>a.out Downloads hello.o project Test.txt<br>composer.phar eclipse hello.s Public Videos<br>Demo.sh eclipse-installer index.html Python<br>Demo.txt~ eclipse-workspace mail Python-3.8.0<br>Desktop examples.desktop Music sample<br>We eliminated the ‘new dir’ directory from the above output.<br>(c) Amity University Online<br><!-- End of picture text -->

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

72 

**2.2 Unix File Handling Notes** The Unix file system is a logical technique of organising and storing huge volumes of data in an easy-to-manage fashion. A file is the smallest unit of storage for information. The Unix file system includes a number of useful features. In Unix, all data is arranged into files. All of the files are separated into folders. The file system is a treelike structure that organises these folders. **2.2.1Commands to Move Around by Path Concept, Creating New Directories** mkdir: Making directories The mkdir command enables us to create one or more new directories. Syntax: $ Mkdir –[Mp] Dirname The –m option stands for mode, and it is used to create a directory with certain permissions. The –p option stands for parent and is used to create all of the non-existing parent directories listed in the provided path. The directory name, which can be either an absolute or a relative path name, is called dirname. On a single command line, we can give several directory names. Note: Absolute and relative paths—A path refers to the exact location of a given file or directory. Basically, directories exist in a tree hierarchy, one inside another and a directory or file is referred through a path, where the path components are delimited by the forward slash (/). There are two types of paths: absolute and relative. The absolute path is written in reference to the root directory and links to a specific file or directory independent of the current working directory, whereas the relative path is a path for a given file or directory in respect to the current working directory. Always remember that an absolute path begins with a forward slash, which denotes the root directory. Furthermore, the absolute path of a file or directory remains constant, whereas the relative path varies depending on the current directory position. The following are some instances (a) The following are two paths to the projects directory, assuming a directory project exists inside another directory usr, existing on the root, and the current working directory is usr: /usr/projects is the absolute path. Projects are on a relative route. (b) Similarly, if the current working directory is projects and there is another directory experiment inside /usr, the following are the two routes to the experiments directory: Absolute path: /usr/experiments Relative path: ../experiments Consider the following example. $ mkdir courses: This command creates a directory by the name courses under the current directory 

Amity Directorate of Distance & Online Education 

73 

**Unix Operating System and Shell Programming** 

**Notes** 

$ mkdir courses faculty placement: This command will create three directories by the names: courses, faculty, and placement. 

The mkdir command aborts if dirname already exists and does not alter the existing directory. 

#### $ mkdir courses 

Since a directory with the name courses already exists, this command generates the following error: 

mkdir: can’t make directory courses 

The folders are established by default with read, write, and execute rights for owners and read and execute permissions for groups and others. However, if we want to make a directory with a specific set of permissions, we can use the following command: 

owners and read and execute permissions for groups and others. However, if we want to make a directory with a specific set of permissions, we can use the following command: $ mkdir –m 746 country This command creates a directory country for the owner, with read, write, and execute permissions; only read permission for the group; and read and write permissions for others. The option –p stands for parent and is used for creating a parent directory in the given path. **Example** $ mkdir –p university/colleges/professors This command creates a directory university, a subdirectory college within the university, and a sub-subdirectory professor beneath that. There are a few scenarios in which the directory is not created and the mkdir command fails with the following error: mkdir: Failed to make directory Any of the following could be the cause of this error: ● There is already a directory with the same name. ● In the current directory, there is an ordinary file with the same name. ● In the current directory, the user does not have read and write permissions to create files and directories. **Line-continuation Characters** We occasionally run across commands that are too long to fit on a single line. The line-continuation character is used to continue such directives in the following consecutive line. The character for line continuation is \(backslash). As a result, when we reach the end of a line in a long command, we must type \(backslash) and push the Enter key without any space or letter after it. The ‘>’ sign in the shell indicates that the current line continues from the preceding line. To retrieve the command’s output, we can type the rest of the command to the right 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

74 

of the ‘>’ sign and then press the Enter key when it’s finished. For a single command, we can use the line-continuation character \(backslash) as many times as we want. Using the mkdir command and the line-continuation character, the following example creates three directories: courses, faculty, and placement (i.e., backslash). $ mkdir courses \ > faculty \ > placement $ **2.2.2 Creating Files – touch, cat** touch: Creating files and changing time stamps Use the touch command to create files and adjust time stamps. The term “time stamps” refers to the last time a file was accessed as well as the last time it was updated. Syntax touch –[ma] time_expression filename ● The –m option is used to change the modification time ● The –a option is used to change the access time in this case. The time_expression that we would provide should be in the following format: MMDDhhmm, where MM: month, DD: day, hh: hour, and mm: minute. When the touch command is used without any options or a time expression, it creates a zero-byte file. **Examples** (a)  $ touch Amit.txt This produces a zero-byte file called Amit.txt. With the touch command, we can easily create many empty files. (b)  $ touch Amit1 Amit2 Amit3 Amit4 

# **Notes** 

Amit1, Amit2, Amit3, and Amit4 are the names of four new files created by this command (without any contents in them). 

(c)  $ touch 09211520 Amit.txt 

This changes the fileAmit.txtmodification and access times to Sep 21 15:20. 

- (d)  $ touch –m 11071015 Amit.txt 

The modification time of the file Amit.txt is set to Nov 07 10:15 with this command. 

(e)  $ touch –a 07120820 Amit.txt 

This will set the file Amit.txt access time to Jul 12 08:20. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

75 

Note: The commands is-I and Is-Lu can also be used to set the modification time and **Notes** access time, respectively, of any file. cat: Showing, creating, and concatenating files The cat command is an abbreviated form of the word concatenate, which meaning ‘combine.’ We may use the cat command to not only create files and view their contents, but also to combine them. When using the cat command, the operator > can be used to join numerous files into a single one. To append to an existing file, use the operator >>. Syntax Cat [-N] [-S] [-V] Files In the table below, the options and parameters provided in the aforementioned syntax are briefly explained: **Table: Describes the choices available with the cat command in a nutshell.** Options Description -n It precedes each line output with its line number. -s It suppresses messages when non-existent files are used in the command. -v It displays non-printing characters, except tabs, new lines, forms, and feeds, that exist in a file. To display new lines, the -e option is used along with the -v option. To display tabs and form feeds, the -t option is used along with the -v option. The new lines are represented by '', tabs are represented by 'Al', and form feeds are represented by '^L'. Showing content:We only need to specify the filename after the cat command to see the contents of any file $ cat Amit This command shows the contents of the file Amit. If more than one filename is supplied, cat will display the contents of all the files one by one, starting with the first file and moving on to the second, third, and so on. $ cat Amit notes.txt The contents of the file Amit are displayed first, followed by the contents of the file notes.txt We use the –n option with the cat command to acquire the line numbering as well as the file contents: $cat –n Amit 1  Today it might rain 2  Thanks so much 3  This is supposed to be a leap year Note: We think that Amit’s file contains a handful of tabs that were put to the file on purpose. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

76 

# **Notes** 

Apart from showing the contents of a file, the cat command can also be used to concatenate the contents of a file. 

Concatenating files: We can use the following command to combine the contents of two files and store them in a third file: 

#### $ cat Amit1 Amit2 >Amit3 

This command saves the contents of the files Amit1 and Amit2 to the file Amit3. If something already exists in Amit3, it will be overwritten. We should use the following command to keep it intact while appending the contents of Amit1 and Amit2. 

$ cat Amit1 Amit2 >>Amit3 

Creating files:We redirect the standard output to a file instead of the monitor when using the cat command to create files, as seen in the following example: $ cat >Amit If we press the Enter key, the cursor will move to the next line, ready for us to write the information we wish to save in the file Amit. Ctrl-d after a few lines of typing Example $ cat >Amit Today it might rain Thanks so much This is supposed to be a leap year Ctrl-d Showing hidden characters in files: As shown in the below figure, the following command displays hidden characters and new lines in the form of $. Today it might rain$ Thanks so much$ This is supposed to be a leap year$ **Figure: New lines are indicated in the form of a dollar sign ($).** TodayIit^Imight^I^Irain Thanks so much This is^Isupposed^Ito be a leap year **Figure: Tabs and form feeds displayed as ^I and ^L** $ cat –veAmit As illustrated in Fig. above, the following command displays hidden letters and tabs as ‘^I ‘ and form feeds as ‘^L’. $ cat –vtAmit Apart from showing the contents of a file, the cat command can also be used to 

Amity Directorate of Distance & Online Education 

77 

**Unix Operating System and Shell Programming** 

**Notes** 

### **2.2.3 Copying Files; Moving Files, Deleting Files and Directories** 

cp: Copying files 

The cp command is used to make a copy of a regular file(s) with a different name. 

#### **Syntax** 

$ cp –[ir] srcfiledestfile 

The original or source filename is srcfile, and the destination filename is destfile. If a file with the same name as the destination file already exists, the contents of the source file will be replaced without warning. 

The -ioption is used for interactive copying, which means that if a file with the same name as the destination file already exists, cp will prompt us before overwriting it. The –r option is used for recursive copying, which is useful when we want to transfer a complete directory (including its subdirectories and files) to a different directory. 

name as the destination file already exists, cp will prompt us before overwriting it. The –r option is used for recursive copying, which is useful when we want to transfer a complete directory (including its subdirectories and files) to a different directory. Example $ cp Amit Amit1 This example copies the file Amit and renames it Amit1. By examining the contents of both files, we can corroborate this. If the contents of both files are identical, it means the Amit file has been successfully transferred under the name Amit1. We may examine the contents of the folders Amit and Amit1 using the cat commands. $ cat Amit Microchip Computer Education Sri Nagar Road, Ajmer Gone time never returns $cat Amit1 Microchip Computer Education Sri Nagar Road, Ajmer Gone time never returns The contents of Amit and Amit1 are discovered to be identical, indicating that the Amit file is transferred into the Amit1 file. $ cp /home/Amit/ajmer/a.bat . The file a.bat is copied from the directory ajmer (a subdirectory of Amit) to the current directory with this command. The current directory is indicated by the period (.) at the end of the copy command. We use the following command for interactive copying: $ cp –iAmit Amit1 If a file with the name Amit1 already exists, we will be notified with the following 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

78 

message before overwriting it: **Notes** cp: overwrite Amit1 (yes/no)? If we want to overwrite the file, we must type y followed by the Enter key. We use the following command to copy a complete directory and its subdirectories: $ cp –r courses latestcourses It will create a clone of the courses directory (with all files and subdirectories) called latestcourses. **mv: Renaming files** The mv (move) command is used to modify a file’s name. Essentially, the mv command copies the file from its current location to another. The link to the previous filename is removed from the directory entry and replaced with a link to the new filename. **Syntax** $ mv oldname newname The filename will be changed from oldname to newname using this syntax. Example $mv Amit Amit2 This command renames or transfers the Amit file to Amit2. When we examine the contents of the file Amit2, we find that they are identical to the contents of the file Amit, which is displayed above. $ cat Amit2 Microchip Computer Education Sri Nagar Road, Ajmer Gone time never returns It implies that the file Amit2 is identical to the file Amit that existed previously. $ mv Amit2 ajmer **or** $ mv Amit2 /home/Amit/ajmer The file Amit2 is now in the ajmer subfolder. In the current directory, the file Amit2 is no longer available. We use the following command to move multiple files: $ mv notes.txt programs.doc /home/Amit/ajmer The files notes.txt and programs.doc are relocated to the ajmer subdirectory from their present location. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

79 

**rm: Removing files Notes** This command clears a directory of one or more ordinary files. By deleting the file’s pointer in the relevant directory, the file is deleted. The link between that filename and the physical file is thus severed, and the file is no longer accessible. **Syntax** $ rm -[irf] filename Each filename is separated by white space in this example. In the table below, the options and parameters provided in the aforementioned syntax are briefly explained: opion Description -i It is used for interactive file deletion, i.e., we will be prompted for confirmation before the file is deleted. -r It is used for recursive deletion, i.e., it is used for removing an entire directory along with its files and subdirectories. -f It is used to forcibly remove a file for which we do not have the write permission. **Table: A brief summary of the rm command’s options is given below.** Examples (a)  $rm notes.txt This command deletes the files notes.txt. (b)  $rm –i programs.doc Before removing the file, this command asks for confirmation. The prompt may be as follows: rm: remove programs.doc (yes/no)? We type y followed by the Enter key to remove the file (or type character n in case we do not want to delete the file). (c)  With a single rm command, we can delete many files. $ rm syllabus notes.txt programs.doc The files syllabus, notes.txt, and programs.doc are all deleted with this command. (d)  $ rm –r courses This command deletes the courses directory’s files and subdirectories, as well as the courses directory itself. (e)  The following command can be used to remove a file that is write protected (and for which we do not have write permission). $ rm –f results Even though we don’t have write rights, this command deletes the results file. rm/rmdir-Remove directory rmdir is a command-line utility for deleting empty directories, whereas rm is a recursive command-line utility for removing directories and their contents. Use rmdir or rm -d followed by the directory name to remove an empty directory: 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

80 

rm -d dirname **Notes** rmdirdirname Use the rm command with the -r (recursive) option to remove non-empty folders and all files within them: rm -r dirname If you delete a directory or a file within it that is write-protected, you will be asked to confirm the deletion. Use rm with the -r (recursive) and -f arguments to remove non-empty folders and all files without being prompted: rm -rf dirname Use the rm -r command followed by the directory names separated by a space to remove multiple directories at once. rm -r dirname1 dirname2 dirname3 To match multiple directories, you can use a wildcard (*) and regular expansions, just as you can with files. **2.2.4 View File - cat, more, pg, less** Displaying and Concatenating Files with the cat Command One of the most useful commands is this one. The following can be done with this command. ● Create files. ● Display the contents of a file. ● Display the contents of more than one file, one after the other continuously. ● Concatenate or append files cat: Displaying the contents of a file This command is frequently used to show the contents of a file. The contents of a file can be displayed on the screen with this command, as illustrated below. In this way, cat is similar to the DOS type command. $cat review This is the output of the cat command, which shows the contents of the file review. $ It’s worth noting that only the contents of the file specified as the command argument are shown. In other words, there is no display of the file name, headers, or EOF indications. The contents of a file are usually displayed on the standard output— the monitor—by default. The contents of a file can be forwarded onto another file if necessary, as seen below, using the redirection operator >. $cat review >review.back 

Amity Directorate of Distance & Online Education 

81 

**Unix Operating System and Shell Programming** 

**Notes** 

#### $ 

The contents of the file review are written into the file review.back when the aforementioned command is run. If review.back already exists, it will be rewritten. If the file review.back does not exist, it will be created and written. Text files are shown with cat. Any effort to show binary files with cat will result in garbage. However, ASCII character files can be shown with the –v option.If the file myreview has lines that include the Bell character (Ctrl-G) for example, the –v option can be used to display the file together with the visible control characters. 

$cat –v myreview 

The ASCII control character ^G (007) will 

ring a bell ^G ^G ^G on the user’s terminal. $ **Concatenation of Files** The contents of multiple files can be displayed by passing the file names as arguments to the cat command, one after the other, as illustrated in the following example. The file names here are sample and bio.data. $cat sample bio.data The content of the file sample presented with thecat command is as follows. The content of the bio.data file, which was used as the second file, is as follows. $ The contents of the second file are presented right after the contents of the first file, without any break or additional information, as seen in the preceding example. Concatenation of files is a method of listing or showing the contents of two or more files in a sequential order. The original contents of the argument files are preserved when they are concatenated. **Appending Files** The >> sign can be used to add the contents of one file to the contents of another. $cat sample >> synopsis $ The contents of the file sample will be appended to the contents of the file synopsis when the aforementioned command line is run. The target file summary will be generated if it does not already exist. **The more Command—Displaying at Will** This is a pager programme that the UCB school has contributed to. This command is used to page through the contents of a file. As parameters, it can take one or more file names. When employed, one screen full of information is displayed at a time, as demonstrated in the example below. The more stops after each screen full of data is displayed, with a message appearing in the bottom left corner of the screen. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

82 

$more trial.txt **Notes** This is a pager program and is a contribution of the Berkeley school. This command is used to view the contents of a file … … – – more(15%)– As seen in the picture above, a number appears inside a parenthesis to the left of the message. This indicates how much of the data has been shown. If all of the information fits on a single screen, it will be displayed at the same time. When files get bigger, using the space bar usually keeps the contents of the file visible. More immediately finishes after displaying the last screen full of information. There are several commands that can be used when there are additional pauses. The h (help) command is the most significant one. This command generates a list of all the alternative commands that may be used at this time. The next paragraphs provide a very brief overview of the behaviour of several of these commands. Using the q (quit) command, the user can exit the more software. One can move ahead by one page by using the command f, and backward by one page by using the command b. The d command can also be used to advance half a page. The return key can be used to advance a single line. The f and b commands both support numeric repeat factors. As a result, if the command is 4f, the display advances four full screens, and if the command is 3b, the display advances three full screens. The current line number can be displayed by using the = (equal to) command. The. (dot) command can be used to repeat the previous command. The more command, as previously established, can accept multiple filenames as inputs, as illustrated below, where sample1, sample2, and sample3 are three separate files. $more sample1 sample2 sample3 When this command is used, all of the files are displayed one by one, page by page, beginning with the first. The more command, however, pauses after the first file is fully displayed, and the message “––more–– (Next file: sample2)” appears. The user must hit the [space bar] or type the f command to continue. The ex modecommands :n and :p are used to switch to the next and previous files, respectively. The user has the option of searching for a pattern in either the forward or backward direction. The command /pattern is used to search forward, and the command pattern is used to search backward. These procedures are comparable to those performed with the vi editor while searching for patterns. A regular phrase could be used as a pattern here. The command v can be used to enter the vi editor from within the more mode, and ZZ,:x, or:wq can be used to exit. Using the! (bang) character and the Unix command as!command, a single Unix command can be executed within more. More has a lot of options, but the two most important ones are –c (clear) and –s (squeeze). Instead of scrolling, the –c option 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

83 

instructs more to display each screen from top to bottom. Without altering the original **Notes** file, the –s option shows the output with single-line spacing. A numeric option can only display the required number of lines. More is, in fact, a filter. It can accept input redirected to it via a pipe, and its output can be redirected to another command via a pipe. Here are two typical examples: $cat trial.txt | more $more trial.txt | wc –l The character | in the preceding example is a pipe symbol that gets its input from the output of the command to its left and feeds it on as input to the command to its right. **The pg Command** The pg command on Unix-like operating systems displays the contents of text files one page at a time. pg shows a text file and takes a break after each “page” (the height of the terminal screen). A prompt appears at the end of each page. The user can then choose to view the next page by pressing the newline key or one of the keys listed below. pg reads from standard input if no file name is specified on the command line. If standard output is not a terminal, pg behaves similarly to cat, but it names each file if there are more than one. If the data comes from a pipe, pg puts it in a buffer file while reading to allow for navigation. Syntax pg [-number] [-p string] [-cefnrs] [+line] [+/pattern/] [file...] **Options:** -number The number of lines per page. Usually, this is the number of CRT lines minus one. -c Clear the screen before a page is displayed, if the terminfo entry for the terminal provides this capability. -e Do not pause and display “(EOF)” at the end of a file. -f Do not split long lines. -n Without this option, commands must be terminated by a newline character. With this option, pg advances once a command letter is entered. -p string Instead of the normal prompt “:”, string is displayed. If string contains “%d”, its first occurrence is replaced by the number of the current page. -r Disallow the shell escape. -s Print messages in standout mode, if the terminfo entry for the terminal provides this capability. +number Start at the given line. +/pattern/ Start at the line containing the basic regular expression pattern given. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

84 

At the prompt, type the commands shown below. Commands that begin withitake **Notes** a positive or negative number as an input. This parameter is interpreted relative to the current position in the input file if it begins with + or -, else it is interpreted relative to the beginning. **Commands:** i<newline> Display the next or the indicated page. id, ^D Display the next half page. If i is given, it is always interpreted relative to the current position. il Display the next or the indicated line. if Skip a page forward, i must be a positive number and is always interpreted relative to the current position. iw, iz Behave as <newline> except that i becomes the new page size. ., ^L Redraw the screen. $ Advance to the last line of the input file. i/pattern/ Search forward until the first or the i-th occurrence of the basic regular expression pattern is found. The search starts after the current page and stops at the end of the file. No wrap around is performed, i must be a positive number. i?pattern?, Search backward until the first or the i-th occurrence of the basic regular i^pattern^ expression pattern is found. The search starts before the current page and stops at the beginning of the file. No wrap around is performed, i must be a positive number. A letter can be appended to the search command. The pattern line is displayed at the top of the screen if t is specified, which is the default. The letters m and b choose the middle and bottom of the screen, respectively. The chosen position is also used in subsequent searches. in Advance to the next file or i files forward. ip Reread the previous file or i files backward. s file name Save the current file to the given file name. h Display a command summary. !command Execute command using the shell. q, Q Quit. If the user clicks the interrupt or quit key while pg is reading from the input file or writing to the terminal, the prompt will appear immediately. In all other cases, these keys will bring pg to a halt. **Example:** (a) pg myfile.txt The contents of the text file myfile.txt are displayed on the first screen, along with a prompt (“:”). The next page is displayed by pressing the Return key, or any of the 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

85 

commands given above can be used to navigate the file. **Notes** (b)  $pg letter.txt -10 This command shows the contents of the file letter.txt one screen page at a time, with each screen page containing 10 lines. (c)  $pg letter.txt +25 From the 25th line, this programme displays the contents of the file letter.txt page by page. (d)  $pg letter.txt +/happy/ This command prints the contents of the file letter.txt from the point in the file where the word joyful appears. The less command: Your system may feature the less command to display one “page” (a terminal full from top to bottom) of text at a time if you want to “read” a long file on the screen. If you don’t have less, you’ll probably have more or pg, which are related programmes. (In fact, the word “less” is a pun on “more,” which appeared before.) The syntax is as follows: less option(s) file(s) You can move any number of pages or lines forward or backward in the files with less; you can also switch between two or more files supplied on the command line. The first “page” of the file appears when you use less. As shown in the following example, a prompt appears at the bottom of the terminal (or terminal window): less ch03 A file is the unit of storage in Unix, as in most other systems. A file can hold anything: text (a report you’re writing, . . : Although less displays the file’s name as a prompt for the first screenful, the basic less prompt is merely a colon (:). The cursor is positioned to the right of this prompt as a reminder to input a less command to instruct less. The prompt, like practically everything else about less, can be changed. Using the less –M option on the less command line for example, causes the prompt to display the filename as well as your location inside the file. Most options can be temporarily set or unset from the less prompt. If you have the brief less prompt (a colon) for example, you can type –M while less is executing. Less responds with “Long prompt (hit RETURN),” and then prompts with the filename, line number, and % of the file seen for the rest of the session. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

86 

While less is running, press “h” (for “help”) to see all of the available less commands and settings. The table below shows some basic (but still useful) instructions. Command Description Command Description SPACE Display next page. V v RETURN Display next line. CTRL-L Redisplay current page. nf Move forward n lines. Help. Move backward one :n Go to next file on command line. page. nb Move backward n lines. :p Go back to previous file on command line. /word Search forward for word. q Quit less. puoni Search backward for word. **2.2.5 head, tail, Cal, banner** head: Displaying top contents of files The head command is used to choose a given number of lines from the file’s beginning and display them on the screen. **Syntax** head –[n] file name The number of lines we wish to choose is given by n. Example head bnk.lst This displays the first ten records (lines) of the provided file when used without an argument. head -3 bnk.lst The first three lines of the file bnk.lst are displayed. We can also specify a number of files. 

# **Notes** 

other. 

head -3 bnk.lst notes.txt 

The first three lines of files, bnk.lst and notes.txt, will be displayed one after the other. 

#### **tail: Displaying bottom contents of the file** 

The tail command selects a number of lines from the file’s end and displays them on the screen. 

#### **Syntax** 

tail –[ncbr] filename 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

87 

-n Selects the last n lines **Notes** -c Selects the last c number of characters -b Selects a specified number of disk blocks -r Sorts the selected lines in reverse order Note; There is one more option that is used with the tail command. In gives an instruction to skip n-1 lines and select the rest until the end of the file. **Examples:** (a)  $ tail -3 bnk.lst The final three lines will be displayed. (b)  $ tail -11bnk.lst It will display the last 11 lines. (c)  $ tail +13bnk.lst It will start extracting from the thirteenth line (it will skip twelve lines) up to the end of the file. (d)  $ tail –40c bnk.lst It will display the last 40 characters of the file bnk.lst. (e)  $ tail –4b bnk.lst It will display the last four disk blocks of the file bnk.lst. A disk block is usually 512 bytes big. (f)  $ tail –3r bnk.lst It will display the last three lines of the file bnk.lst in reverse order, that is, the last line will appear first followed by the second last line. (g)  $ head -30 a.txt | tail +25> b.txt It extracts lines numbering from 25 to 30 from the file a.txt. The head utility extracts the first 30 lines from the file a.txt and pipes them to the tail utility, which skips the first 20 lines and extracts lines 25 to 30. The results are then stored in file b.txt. **cal: Displaying calendar** The cal command displays the calendar for the month and year supplied. **Syntax:** cal {month [1-12]} {year[1-9999]} Here, values 1–12 represent the month, and values 1–9999 represent the year. **Examples** (a)  Use the cal command without any parameters to display the current month’s calendar (refer to Fig. Calendar of current month and specified month). 

Amity Directorate of Distance & Online Education 

|88<br>**Notes**<br>|$cal<br>(b)  Write the following<br>Calendar of current<br>$ cal 3 2012<br>(c)  Specify the year in<br>year, as seen in Fig<br>$ cal 2012<br>**Figure: Calen**<br> <br># cal<br>April 201<br>S M Tu <br>1 2 3 <br>8 9 10 <br>15 16 17 <br>2223 24 <br>29 30<br>Jan|**Unix Operating**<br>command to see the March 2<br>month and specified month).<br>the cal command to display<br>. The entire year’s calendar.<br>**dar of current month and spe**<br>sity<br># cal 3 2012<br>2<br>March 2012<br> WTh F<br>Ｓ７<sup>S M Tu W </sup><br> 4 5 6<br> 11 12 13 14 4 5 9 7 <br>181920 21 11 12 13 14 <br> 25 26 27 28 18 192021 <br>25 2627 28 <br>Feb|**System and Shell Programming**<br>012 calendar (refer to Fig.<br>the calendar for the entire<br>**cified month**<br>Online<br> <br><sup>Th F </sup>Ｓ3<br>1 2<br> 8 9 10<br> 15 16 17<br> 22 23 24<br> 29 30 31<br>Mar|
|---|---|---|---|
||<br><br>s1 <sup>MTuWTh F </sup>S7<br>23<br>56<br>8<br>11121314<br>151617<br>1920 21<br>22232425262728<br>293031|ver<br><br>SMTuwTh F s<br>1 23<br>5 6 7 8 910<br>12131415161718<br>19202122232425<br>2627 28 29|<br><br>sMTuwTh F S<br>1 2 3<br>4 5 678 910<br>11121314151617<br>18192021222324<br>25262728293031|
||Un<br>Apr<br>SMTuwTh F S<br>1 234 567<br>8<br>1011121314<br>15161718192021<br>22232425262728<br>2930|<br>May<br>M Tu WTh<br>S<br>1 234<br>678 9 101112<br>13141516171819<br>20212223242526<br>272829 30 31|<br>Jun<br>SMTuwTh F S<br>1 2<br>34 567 8 9<br>10111213141516<br>17181920212223<br>24252627282930|
||y<br>inr<br>SMTuWTh F S<br>1234567|<br>Aug<br>SMTuwTh F S<br>1234|<br>Sep<br>M1 TuwThF s<br>1|
||it<br>     <br>89 1011121314<br>15161718192021<br>22232425262728<br>293031|<br>   <br>5 618 91011<br>1213 1415161718<br>19202122232425<br>262728293031|<br><br>2 3 4 5 6 7 8<br>9101112131415<br>23242526272829<br>30|
||<br>po<br>sM TuwThF s<br>123456|<br>Nov<br>S M Tu W ThF s<br>123|<br>Dec<br>MTuwTh F s<br>1|
|Amity Directorate of Di<br>(c)|stance & Online Education<br>**Fig**<br> <br>     <br>78<br>10111213<br>14151617181920<br>21222324252627<br>28293037|**ure: Calendar of the entire ye**<br> <br>  <br>4 5 678910<br>11121314151617<br>18192021222324<br>25 2627282930|**ar**<br> <br><br>2 3 4 5 67 8<br>91011 12131415<br>161718 19202122<br>23242526272829<br>3031|



**Unix Operating System and Shell Programming** 

89 

**banner command Notes** In Linux, the banner command prints ASCII character strings in large font on the standard output. When you wish to display a string when someone logs in using the terminal, this is beneficial. The character ‘#’ is used to form the strings. As we demonstrate the command here, this will become evident. The banner command in Linux is used to print an ASCII character string to standard output in huge letters. **Syntax:** banner text Example: (a)  banner Hello Output: LinuxForDevices> banner Hello # # # #林林林林# # #### # # # ####### ##林## # # # # # # # # # # # # # # # # # # # # #林林林林＃ #### (b) banner LinuxForDevices Output LinuxForDevices> bannerLinuxForDevices 林林林林林林 # #林林# #林林林林 林林林林林林 ## ## 林林林林# # #林林林# ## #林林林# ## # # # ##林# # # #林林# # #林林林林# Only the first 10 characters of the string are printed in the banner, as can be seen. This corresponds to what we saw in the man page before. Output text across multiple lines using banner By default, a banner shows different words on separate lines. So all we have to do now is make sure our string doesn’t contain any words that are longer than 10 characters. banner Linux For Devices 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

90 **Unix Operating System and Shell Programming** LinuxForDevices> banner Linux For Devices **Notes** # # # # # # # ## # # # # # ## # # # # # # # ####### # # #### # ####### # #### ##### # # # ##林林# # # # # #### # # #林林林林# ###### # 林#林# ###### ##林＃ # # # # # # # # # # ##林林# # # ###林# #### # # # # # # # # # # # # #林林林## ###＃## ## #### #林#林## #### **2.2.6 file, wc, sort, cut** file: Determining File Type This command detects the file type of the provided name, that is, whether it is a file or a directory. To determine the type of a file, the command performs a series of checks or tests on it. **Syntax** file [-f filelist]files filelist -f the type of files in the file filelist is determined. Filenames whose file type we want to figure out. **Examples** (a) $ file matter.txt matter.txt:  English text This command checks whether matter.txt is a directory, a special device file, or a regular file. If matter.txt is a regular text file, it checks to see if it’s empty and displays the message ‘empty.’ If the file matter.txt is not empty, the file command looks to see if it starts with a magic number, which is a numeric or string constant that indicates the sort of file if it is not suitable for human reading. It’s important to remember that files that aren’t ASCII text files, like as executables, archives, and libraries, have a magic number at the start. If matter.txt does not contain a magic number, the file command examines the first 512 bytes of the file to determine its language (i.e., whether its language is English, a programming language, or some other special data). The file command reveals the type of the supplied file based on all of these assessments. Amity Directorate of Distance & Online Education 

|**Unix Operating System and Shell Programming**<br>91<br>**Notes**<br>(b)  The following example displays the file type of all the files and directories in<br>the current directory.<br>$ file *<br>(c)  The file type of all the files mentioned in the file, filenames, is displayed in the<br>following example.<br>$ file –f filenames<br>line<br>|
|---|
|<br>$ 1s - 1<br>total 148<br>|
|y O<br>-rw-r--r--<br>1 root root<br>34878 Feb 22 17:30 a.png<br>-rw-r--r--<br>1 root root<br>34779 Feb 22 17:28 a.png.z<br>---J--J-J-<br>1 root root<br>18 Feb 22 14:51 customers.txt<br>--w-r-x--x<br>1 root root<br>6 Feb 22 14:51 letter.txt<br>-r-----r--<br>1 root root<br>113 Feb 22 17:08 matter.txt<br>drwxr-xr-x<br>2 root root<br>512 Feb 22 16:39 projects<br>-rw-r--r--<br>1 root root<br>892 Feb 22 17:21 transact.txt|
|ity Universit<br>$ file matter.txt<br>matter.txt:<br>English text<br>$ file customers.txt<br>customers.txt: ascii text<br>$ file a.png<br>a.png:<br>PNG image data<br>$ file a.png.z<br>a.png.z:<br>packed data<br>$ file projects<br>projects:<br>directory<br>$ file *<br>a.png:<br>PNG image data<br>a.png.z:<br>packed data<br>customers.txt:ascii text<br>letter.txt:<br>commands text<br>matter.txt:<br>English text<br>projects:<br>directory<br>transact.txt: ascii text<br>$ cat filenames<br>letter.txt<br>a.png<br>transact.txt|
|Fig: File types using the file command<br>The file letter.txt is defined as the command text in this output of the file command<br>since it has the execute permission.<br>**sort: Sorting files**<br>(c) Am<br>$ file -f filenames<br>letter.txt:<br>commands text<br>a.png:<br>PNG image data<br>transact.txt: ascii text|



Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

92 

It’s used to sort files either line-by-line or by specific fields, with fields referring to **Notes** words separated by one of the following: white space, tab, or special symbol. **Syntax** sort [-n][-r][-f][-u] filename Option Description -n Sorts numerical values instead of ASCII, ignoring blanks and tabs -r Sorts in reverse order -f Sorts upper and lower case together, that is, ignores the difference in upper and lower case Displays unique lines, that is, it eliminates duplicate lines in the output filename Represents the file to be sorted The first character of each line in the filename will be used to sort the lines in alphabetical order. The following is another way to use the sort command: **Syntax:** sort +p1 - p2 filename This restricts the sort to characters beginning with field p1 and ending with field p2. If p2 is not specified, the characters from field p1 to the end of the line will be used to sort the data. **Examples** (a)  $ sort +3 -5bnk.lst This command skips the firstthreefields and uses the fourth and fifthfields for sorting the filebnk.lst. (b)  $ sort +4 -5bnk.lst This command skips the firstfourfields and uses the fifth field for sorting the filebnk. lst. (c)  $ sort +5bnk.lst This command skips the firstfivefields and uses the sixth and the rest of the fields up till the end of the line for sorting the filebnk.lst. (d)  $ sort bnk.lst -o bank.lst This command sorts the filebnk.lst and stores the result in bank.lst. (e)  $ sort +0 -1 bnk.lst This command sorts the filebnk.lston the basis of the firstfield. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

93 

(f)  $ sort +2 -5bnk.lst **Notes** This command sorts the filebnk.lst from the third to the fifthfields. (g)  $ sort +4b bnk.lst This command sorts the filebnk.lst on the fifthfield after ignoring leading blank spaces. The -f option is used to ignore the upper- and lower-case distinction. (h)  $ sort +3bf bnk.lst The command will sort the fourthfield after ignoring leading blank spaces and sort the upper- and lower-case data together. The -n option is used for sorting the file on the basis of numerical values rather than ASCII values. (i)  $ sort -n +3 -4 a.bat The command sorts the file a.bat on the fourth field, on the assumption that it is a numerical field. The -r option is used for sorting a given file in reverse order. (j)  $ sort -r link.lst The command will sort the filelink.lst in the reverse order. The -u option will eliminate duplicate lines in the sorted output. (k)  $ sort -nu +3 -4 a.bat The command sorts the file a.bat on the fourthfield after eliminating duplicate lines wc: Counting Lines, Words, and Characters The wc command is used to determine the number of source code lines in any Unix-based application software. By default, it displays all three counts of a file: characters, words, and lines. **Syntax** wc [options] filename The wc command’s options and arguments are briefly detailed below: Option Description -1 It returns the total number of lines in a file. -W It returns the total number of words in a file. O- It returns the total number of characters in a file. filename It is the name of the file whose number of characters, words, or lines we wish to know. **Examples:** (a) $ wcphone.lst The number of lines, words, and characters in this file will be displayed. If we only want to see the number of lines, words, or characters in the file, we can use the –l, –w, and –c options with the wc command. wc –l phone.lst $ wc –l phone.lst 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

94 

The number of lines in the file will be displayed. Similarly, the –w option returns the **Notes** total number of characters in a file, whereas the –c option returns the total number of words in a file. (b)  The following script creates a file book from the three files, chapter 1, chapter 2, and chapter 3, and counts the number of lines in it. mergefiles #!/bin/bash cat school.txt > book cat course.txt >> book cat xyz.txt >> book n=`cat book | wc –l’ echo “There are $n number of lines in the file book” $./mergefiles **Output** There are 13 number of lines in the file book Note; wc-I counts the number of lines in the output of the cat book command (contents of book file). The output is then stored in the variable n. (c)  The following script counts the number of persons logged in. Countlogged #!/bin/bash n=`who | wc –l’ echo “There are $n users logged onto the system” **Output** There are 3 users logged onto the system cut: Slicing Input Slicing (cutting) a file vertically is done with the cut command. Both the fields and the columns are identified. **Syntax:** cut [options] filename The following are the options available when using the cut command: 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

95 

Option Description **Notes** This is used for cutting columns. -f This is used for cutting fields. The fields are assumed to be separated by tab space. filename This represents the file from which we wish to cut the desired columns or fields. **Example:** (a)  $ cut –c 7–21,20–25bnk.lst This retrieves characters 7–21 and 20–25 columns (characters) from the filebnk.lst. (b)  $ cut –f3bank.lst We get field number 3 of the file bank. lst provided the fields are separated by tab space. In most cases, files do not include fixed-length records, and fields may be terminated by characters other than tabs, such as ‘,’ and ‘|’. As a result, we define the field delimiter with –d (delimiter). (c)  $ cut –f3,4 –d “,” txt.lst It will show the third and fourth fields of the txt.lst. A, separates each word in the file txt.lst (comma). Unix can treat text files as textual databases, with each word in the file acting as a field. Let’s make two files with the following names to better understand cutting and pasting-- **Names and Telephone.** The names file may have the following contents. 101 Anil 102 Ravi 103 Sunil 104 Chirag 105 Raju The telephone file may have the following content. 101 2429193 102 2627312 103 2456789 104 2646189 105 2547856 (d)  If we only want to remove the second word (field) from the file Names, we may use the command below. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

96 

# **Notes** 

$ grep "Unix" * ch01:Unix is a flexible and powerful operating system ch01:When the Unix designers started work, little did ch05:What can we do with Unix? $ 

When grep searches many files, the filename where each matching line of text is found is displayed. If you don’t give grep a filename to read, it will read standard input instead; this is how all filter programmes work: 

$ cut –f2 Names We get the following output on the screen. Anil Ravi Sunil Chirag Raju (e)  $ cut –f2 Name >nn (f)  $ cut –f2 Telephone >tt The names and phone numbers will be saved in two separate files, nn and tt. **2.2.7 grep, cmp, comm., diff** grep The grep programme looks for lines with the pattern n in a file or files. The syntax is: grep “patter n” file(s) The command g/re/ p in the ed (a Unix line editor) means “globally search for a regular expression and print all lines containing it,” which means “globally search for a regular expression and print all lines containing it.” A regular expression is a combination of plain text (for example, a word) and special characters that are used to match patterns. Regular expressions can be used to specify sophisticated text patterns once you’ve learned more about them. The most basic application of grep is to seek for a single-word pattern. It can be used in a pipe to send to the standard output just the lines of the input files that contain a specific string. But first, let’s look at an example of reading from files: For example, search all files in the working directory for the word Unix. To quickly grep all filenames in the directory, we’ll use the wildcard *. $ grep "Unix" * ch01:Unix is a flexible and powerful operating system 

Amity Directorate of Distance & Online Education 

|**Unix Operating Sy**<br>To list your<br>which only displ<br>in August). Thos<br>redirected.<br>The grep o<br>that lists some o<br>**Option**<br>–v<br>Print<br>-n<br>Print<br> <br>$ 1s -1<br>-rw-rw-<br>-rw-rw-<br>-rw-rw-<br>-rw-rw-<br>$|**stem and Shell Programming**<br>directory, the sample use<br>ays lines containing the s<br>e lines end up on the ter<br>ptions allow you to fine-tu<br>f the options.<br>**Table: Som**<br>all lines that do not match<br>the matched line and its li<br> <br>| grep "Aug"<br>rw- 1 johndoc<br>rw- 1 johndoc<br>r--<br>1 john doc<br>r--<br>1 carol doc|97<br>**Notes**<br>s ls –l. grep is fed the standard output of ls –l,<br>tring Aug. (that is, files that were last modified<br>minal screen since grep’s standard output isn’t<br>ne your search. Some grep options is a table<br>**e grep options**<br>**Description**<br>pattern.<br>ne number.<br>rsity Online<br>11008 Aug 6 14:10 ch02<br>8515 Aug 6 15:30 ch07<br>2488 Aug 15 10:51 intro<br>1605 Aug 23 07:35 macros|
|---|---|---|
|-1<br>print     i<br>-c<br>print<br>-i<br>matc<br>Next, let’s u<br>by zero or mor<br>followed by Aug<br>$ ls -l | grep<br>-rw-rw-r-- 1<br>$ **Example:**<br> <br>Consi<br>|only the names of files wit<br>only the count of matchin<br>h either uper-or lowercase<br>se a regular expression<br>e other characters (abbre<br>:<br>“carol.*Aug”<br>carol doc 1605 Aug 23 07<br>ity<br>der the file bank.1st w<br><br>|i h matching lines (lowercase letter “I”).<br>g lines.<br>.<br>that tells grep to find lines with carol, followed<br>viated in a regular expression as “.*”),* then<br>:35 macros<br>Unive<br>ith the following content.<br><br>|
|(a) $ grep “<br>(c) A<br>101<br>102<br>103<br>104<br>105<br>106<br>107<br>108<br>109<br>110|[mM]ic*[rR]ochipbank.lst<br>m<br>Aditya<br>0<br>Anil<br>10000<br>Naman<br>0<br>Rama<br>10000<br>Jyotsna<br>5000<br>Mukesh<br>14000<br>Yashasvi 14500<br>Chirag<br>0<br>Arya<br>16000<br>Puneet<br>130|<br>14/11/2012<br>current<br>20/05/2011 saving<br>20/08/2009 Current<br>15/08/2010 saving<br>16/06/2012 saving<br>20/12/2009<br>current<br>30/11/2011 saving<br>15/12/2012<br>Current<br>14/12/2010<br>Current<br>16/11/2009 saving|



Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

98 

This example searches the file bank.lst for a line with the pattern mic/Mic and any **Notes** number of repetitions of the character c, then r/R, and finally chip. Nothing will display in the output since the file bank.lst used in the command does not contain the pattern Microchip. (b)  $ grep current bank.lst **Output** 101 Aditya 0 14/11/2012 current 106 Mukesh 14000  20/12/2009 current (c) $ grep current bank.lstbnk.lst Both the files bank.lst and bnk.lst are searched for the string current, and the filenames are displayed on the left side of the result. **cmp** The cmp command compares two files and displays the line number where the first difference appears. If the files being compared are identical, the cmp command produces no output. Syntax cmp [[-l][-s]] file1 file2 [skip1] [skip2] Option Description -1 It prints the byte number and the differing byte values in octal for each difference. -S It displays nothing but the return exit status on the screen. The status returned can be any of the following: 0: If the two files are identical 1: If the two files are different >1: If an error occurs while reading the files file1 and file2 These are the files to be compared. skip1 and skip2 These are the optional byte offsets from the beginning of file1 and file2 respectively, where we wish to begin the comparison of files. The offset can be specified in decimal, octal, and hexadecimal. The offsets in hexadecimal and octal formats have treed ., r ,, e eced  l **Example** Consider the following material in two files, users.txt and customers.txt. users.txt customers.txt John John Peter Charles Troy Troy The commands that are used to compare the two files are listed below. $cmp users.txt customers.txt 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

99 



<!-- Start of picture text -->
The cmp command compares the files users.txt and customers.txt and prints the<br>results. Notes<br>users.txt customers.txt differ: byte 6, line 2<br>The byte point where the first difference between the two files (users.txt and<br>customers.txt) occurs is 6, according to the report.<br>For each difference detected in the two files, the following example provides the list<br>of byte positions and the differing byte values in octal format:<br>$cmp -l users.txt customers.txt<br>As a result, we receive the following output:<br>cmp -1 users.txt customers.txt<br>6 120 103<br>145 150<br>8 164 141<br>9 145 162<br>10 162 154<br>11 12 145<br>12 124 163<br>13 162 12<br>14 157 124<br>15 171 162<br>16 12 157<br>cmp: EOF on users.txt<br>Fig: List of byte locations and the differing bytes in the two files users.txt and<br>customers.txt<br>The output reveals the byte positions of the difference between the two files,<br>as well as the fact that the users.txt file is smaller than the customers.txt file when<br>compared to the content of customers.txt.<br>The status obtained after comparing the two files is shown in the example below.<br>$ cmp -s users.txt customers.txt<br>The exit status is returned in this example. We get a result of one when we display<br>the exit status value, confirming that the two files are not identical but distinct.<br>cmp -s users.txt customers.txt<br>echo $?<br>cmp -$_users.txt customers.txt 12 14<br>echo $?<br>$$1$$日<br>Comparison between files and display of status<br>The next example compares the two files after removing the offsets of 12 and 14<br>bytes from each file.<br>$ cmp -s users.txt customers.txt 12 14<br>We get an output 0 when we display the return status (Fig. Comparison of files and<br>display of status), confirming that the two files are identical after the offset values are<br>entered.<br>(c) Amity University Online<br><!-- End of picture text -->

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

100 

**comm. Notes** The comm command shows or hides the material that is shared by two files. The output is presented in a column format, with the first column representing output from the first file and the second column representing output from the second file. Syntax: comm [-1] [-2] [-3 ]file1 file2 Option Description -1 It suppresses the display of the content that is unique to file1. It also displays the unique content in file2. -2 It suppresses the display of the content that is unique to file2. It also displays the unique content in file1. -3 It suppresses the display of the content that is common to both file1 and file2, that is, it displays the unique content in file1 and file2. file1 and file2 These are the two files being compared. Note: When the comm command is executed without any options, the output will comprise three columns, where the first column displays content unique to the first file, the second column displays content unique to the second file, and the third column displays content common to both the files. **Examples:** Let’s say we have two files with the following content: users.txt and customers.txt. users.txt customers.txt John John Peter Charles Troy Troy (a)  The output of this example compares the two files (users.txt and customers. txt) and is displayed in three columns. The first column shows content that is unique to the first file, the second column shows content that is unique to the second file, and the third column shows content that is shared by both files (Fig: Output of the comm command on comparing two files) $comm users.txt customers.txt John Charles Peter Troy $ comm -1 users.txt customer.txt John CharlesTroy $ comm-2 users.txt customers.txt John Peter Troy $ comm-3 users.txt customers.txt Charles Peter $comm users.txt customers.txt Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

101 

(b)  This example compares the two files, users.txt and customers.txt, and **Notes** suppresses the unique material in users.txt while displaying the unique content in customers.txt (Fig: Output of the comm command on comparing two files). $comm -1 users.txt customers.txt (c)  This example compares the two files users.txt and customers.txt, suppressing unique text in customers.txt while displaying unique content in users.txt (refer to Fig. Output of the comm command on comparing two files). $comm -2 users.txt customers.txt (d) This example compares the two files stated above and removes the common material found in customers.txt and users.txt (refer to Fig. Output of the comm command on comparing two files). $comm -3 users.txt customers.txt **diff** When comparing two files, the diff command is used. The command produces no output if there are no differences between the two files being compared. Otherwise, it shows the output showing the modifications that must be done to the first file in order for it to match the second file. **Syntax:** diff file1 file2 All of the differences between the two files are displayed in a format that consists of two numbers separated by a character. The line number in the first file is represented by the number to the left of the character, while the line number in the second file is represented by the number to the right of the character. Any of the following characters can play the role: 1.  d: delete 2.  c: change 3.  a: add **Example** Assume we have two files with the following content: users.txt and customers.txt. users.txt customers.txt John John Peter Charles Troy Troy When the two files are compared, we get the following result. $ diff users.txt customers.txt 2c2 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

102 

< Peter **Notes** -- > Charles Note: The<character precedes the lines from the first file and >precedes the lines from the second file. The difference between the two files is only one line, according to this output. It means that if the second line in the first file (users.txt) is replaced with the second line in the second file (customers.txt), both files will be identical. Let’s change the text of the first file users.txt to better understand the diff command: users.txt John Peter Charles When we compare the two files, keeping the content of customers.txt the same as previously, we get the following result. $ diff users.txt customers.txt 2d1 < Peter 3a3 > Troy To make users.txt the same as customers.txt, delete the second line, Peter, and add the third line, Troy, from customers.txt after the third line in users.txt, according to the output. **2.2.8  expr, bc, exit** expr To evaluate a specific expression, use the expr command. Syntax: expr arg1 operator arg2 ... Here, arg1, arg2, ... represent the arguments that combine with operators to form the expression to be evaluated. **Examples:** (a) $ i=2 (b) $ j=4 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

103 

Output **Notes** expr $i + $j 8 The aforementioned example adds the values of variables i and j. Similarly, the following example displays the value of the addition of the values of variables iand j assigned to variable k. k=`expr $i+ $j` $ echo $z 8 The following example adds constants 2 and 4. $ echo $z 8 The following example adds constants 2 and 4. $ expr 2 + 4 8 The following example multiplies values 5 and 3. $ expr 5 \* 3 15 The * (asterisk) is escaped by a \ (backslash) to be treated as the multiplication symbol, hence multiplying 5 by 3. Note: Asterisk (*) refers to all files in the current directory. Hence\(backslash)is used to escape it, that is, \*is treated as the multiplication symbol. **bc** By typing the bc command at the shell prompt, the calculator (or base conversion) mode is activated, and the $ prompt is removed. The calculator’s input is taken line by line. We must first enter an expression, following which the result is produced by the Unix command. **Examples** (a) $ bc 10/2*2 10 2.5*2.5+2 8.25 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

104 

quit **Notes** On typing quit, the bc command ends Note: In order to get precise answers while working with a floating point number, we set the variable scale to a value equal to the number of digits after the decimal point. (b) $ bc scale=1 25/2 12.50 If the answer of an expression is greater than the scale value set after setting the scale variable, the scale value is ignored and the right answer is displayed. Base conversion is another useful function of bc. (c) $ bc ibase = 2 obase = 16 1010 A quit When the variables ibase and obase are set to 2 and 16, all input values are converted to binary numbers, and all output values are presented in hexadecimal format. Functions like sqrt, cosine, sine, and tangent are likewise supported by bc. sqrt() is a built-in function, however s() and c(), which stand for sine and cosine, will only work if bc is run with the –l option. **Exit** The exit command ends a programme early. When a script encounters an exit statement, execution is terminated, and control is returned to the calling programme. Syntax exit % operator It returns the remainder. The following are examples: **Examples:** (a)  16 % 4 will return 0 (b)  15 % 4 will return 3 

Amity Directorate of Distance & Online Education 

105 

**Unix Operating System and Shell Programming** 

**Notes** 

- (c)  The script below is used to enter a number and determine whether or not it is a prime number. 

fi ndprime #!/bin/bash echo –n “Enter a number: “ read n i=2 while [[ i –ltn ]] do ((m = n % i)) if test $m –eq 0 then echo “The number, $n is not prime number” exit fi ((i=i+1)) done echo “The number, $n is a prime number” **Output** Enter a number: 15 The number, 15 is not prime number Enter a number: 19 The number, 19 is a prime number If n is not divisible by any number between 2 and n-1, it is a prime number. We begin dividing the variable n by numbers 2 and up in this shell script. We leave the loop and indicate that the number is not prime if it is divided by any integer between 2 and n-1 (the residual returned is 0). **2.2.9 Getting Online Help; Manual Pages** If you are new to the LINUX operating system and are having problems using the command-line utilities supplied by LINUX, you should first learn about the help command, which, as its name implies, assists you in learning about any built-in command. As previously stated, the help command simply shows information on shell built-in commands. The syntax is as follows: 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

106 

# **Notes** 

#### **Options for help command** 

- -d option: It’s useful when you just want a quick overview of a shell’s built-in command, as it merely provides a brief description. 

- -m option: It uses a pseudo-manpage format to display usage. 

- -s option: For each topic matching, it merely shows a brief usage overview. 

#### **Using help with options** 

Using -d: This option simply tells you what a command does without going into depth about its alternatives or other information. 

// syntax for help command $help [-dms] [pattern ...] The pattern supplied in the syntax above relates to the command you want to learn more about, and if it matches any shell built-in command, help will offer you more information about it; if it does not, help will produce a list of help subjects for your convenience. The d, m, and s in this example are help command options. **Using help Command** To make you understand more easily about what help command does let’s try help command for finding out about help itself. // using help $help help help: help [-dms] [pattern...] Information regarding built-in commands is displayed. Short summary of built-in commands are displayed. If PATTERN is specified, full help will be provided for all commands that match PATTERN; otherwise, a list of help topics will be printed. Options: -d        output short description for each topic -m        display usage in pseudo-manpage format -s        output only a short usage synopsis for each topic matching PATTERN Arguments: PATTERN   Pattern specifying a help topic Exit Status: Returns success unless PATTERN is not found or an invalid option is given. /* so that’s what help command does telling everything about the command and helping you out */ 

Amity Directorate of Distance & Online Education 

107 

**Unix Operating System and Shell Programming** 

**Notes** 

// using help with -d $help -d help help - Display information about built in commands. Using -s: This is the option to use if you only need to know the syntax of a command. 

// using help with -s $help -s help help: help [-dms] [pattern ...] Using -m: This is used to display information about a command in pseudomanpage format. // using help with -m $help -m help NAME help - Display information about builtin commands. SYNOPSIS help [-dms] [pattern ...] DESCRIPTION Display information about builtin commands. Displays brief summaries of builtin commands. If PATTERN IS specified, gives detailed help on all commands matching PATTERN, otherwise the list of help topics is printed. **Options:** -d        output short description for each topic -m        display usage in pseudo-manpage format -s        output only a short usage synopsis for each topic matching PATTERN Arguments: PATTERN   Pattern specifying a help topic Exit Status: Returns success unless PATTERN is not found or an invalid option is given. SEE ALSO bash(1) IMPLEMENTATION 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

108 

GNU bash,version 4.3.11(1)-release (i686-pc-linux-gnu) **Notes** Copyright (C) 2013 Free Software Foundation, Inc. License GPLv3+: GNU GPL version 3 or later **Manual Pages:** The man page (sometimes known as the manual page) is a documentation handbook for various commands used in unix and unix-like operating systems. Man command name can be used to check any command’s manual entry. Let’s consider printF command for demonstration: man printf **Output** PRINTF(1)            User Commands                     PRINTF(1) NAME printf - format and print data SYNOPSIS printf FORMAT [ARGUMENT]... printf OPTION DESCRIPTION Print ARGUMENT(s) according to FORMAT, or execute according to OPTION: --help display this help and exit --version output version information and exit FORMAT controls the output as in C printf.  Interpreted sequences are: \”     double quote \\     backslash 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

109 

\a     alert (BEL) **Notes** ... If you look closely at the output above, you’ll notice that the top line contains PRINTF(1), and the 1 in braces is the kind of man entry. The number corresponds to a certain portion of the manual page. On Research Unix, BSD, macOS, and Linux, the documentation is divided into eight sections: **Section Description** 1 General Commands 2 System Calls 3 Library functions, covering in particular the C standard library 4 Special files (usually devices, those found in /dev) and drivers 5 File formats and conventions 6 Games and screensavers 7 Miscellanea 8 System administration commands and daemons Continuing with the PRINTF example, try the following command for all entries: man -a printf **Output** PRINTF(1)                  User Commands              PRINTF(1) NAME printf - format and print data SYNOPSIS printf FORMAT [ARGUMENT]... printf OPTION DESCRIPTION Print ARGUMENT(s) according to FORMAT, or execute according to OPTION: --help display this help and exit 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

110 

**Notes** --version output version information and exit FORMAT controls the output as in C printf.  Interpreted sequences are: \”     double quote ... When you type q to leave, the text below shows on the terminal; hit enter to see another printf entry. --Man-- next: printf(3) [ view (return) | skip (Ctrl-D) | quit (Ctrl-C) ] Output Continued PRINTF(3)          Linux Programmer’s Manual             PRINTF(3) NAME printf, fprintf, dprintf, sprintf, snprintf, vprintf, vfprintf, vdprintf, vsprintf, vsnprintf - formatted output conversion SYNOPSIS #include int printf(const char *format, ...); int fprintf(FILE *stream, const char *format, ...); int dprintf(int fd, const char *format, ...); int sprintf(char *str, const char *format, ...); int snprintf(char *str, size_t size, const char *format, ...); #include int vprintf(const char *format, va_list ap); int vfprintf(FILE *stream, const char *format, va_list ap); ... 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

111 

**Notes** Some useful man command options: 1) -f option man -f printf Output: If printf is available, it will provide a short summary of it, comparable to printf - format and print data 2) -k option 

printf - format and print data 2) -k option man -k printf Output: It will look for keywords in the short manual page descriptions and display any matches. printf   (1)  - format and print data printf   (1p)  - write formatted output printf   (3)  - formatted output conversion printf   (3p)  - print formatted output printf [builtins]    (1)  - bash built-in commands, see bash(1) 3) -w option It prints the location of cat files that will be displayed rather than the content of files. man -w printf Output: /usr/share/man/man1/printf.1.gz 4) -K option It will search for text in all manual pages. man -K printf Output: It will display all man entries containing the printf keyword, and you can press enter to view the second entry after each entry has been displayed. Consider the following scenario: 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

112 

The command printf prompts you to examine the second entry; you may either skip **Notes** it or quit to end the command. --Man-- next: git-show(1) [ view (return) | skip (Ctrl-D) | quit (Ctrl-C) ] **2.2.10  Meta Characters, Wildcards** Meta characters are unique characters that represent something other than themselves. Meta characters are characters that are neither letters nor numerals, as a rule. The shell, like grep, sed, and awk, has its own collection of meta characters known as shell wildcards. Shell meta characters can be used to group commands, abbreviate filenames and pathnames, redirect and pipe input/output, and run commands in the background, among other things. Regular expression meta characters are a set of meta characters used by programmes like grep, sed, and awk to match patterns. Shell meta characters should not be confused with these. Metacharacter Purpose Example Meaning s Variable substitution Sets the variable name to Tom set name=Tom; displays the value stored echo $name there. Tom History substitution εi Re-executes the third event from the history list. Filename substitution rm * Removes all files. ? Filename substitution 1s?? Lists all two-character files. [] Filename substitution cat f[123] Displays contents of f1 , f2 , f3 . Command separator 1s;date;pwd Each command is executed in turn . & Background 1p mbox& Printing is done in the processing background. Prompt returns immediately. < Redirection of output 1s > file Redirects standard output to file . Redirection of input 1s < file Redirects standard input from file . >& Redirection of output 1s >& file Redirects both output and and error errors to file . Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

113 

>! If noclobber is set, 1s >! file If file exists, truncate and **Notes** override it overwrite it, even if noclobber is set. i<< If noclobber is set, 1s >>! file If file does not exist, override it create it; even if noclobber is set. () Groups commands to (1s ; pwd) >tmp Executes commands and be executed in a sends output to tmp file. subshell {} Groups commands to { cd /; echo Changes to root directory be executed in thiss$cwd } and displays current shell working directory. To make working with files easier, shells support a large number of wildcards. A wildcard is a shell expression that expands to a number of file names — that is, to all files that match the expression. Wildcards are commonly referred to as globs. Globbing is the process of using globs. **The * Wildcard** A star, or asterisk (*), character is the primary wildcard. (This is referred to as a splat by Java programmers.) A single star can match anything and nothing, and it has a Zen-like quality to it. To make a more particular phrase, you usually need to pair a star with some other characters. *.txt for example, matches all file names that end in.txt, including the following: .txt a.txt a_very_long_name.txt A_FILE_NAME_WITH_UPPERCASE_LETTERS.txt The * denotes that you are unconcerned with the letters preceding the.txt. An phrase like *.txt will usually match all text files. The wildcard expression can be fine-tuned even more. a*.txt for example, matches all file names that begin with the letter a and end with.txt. The * indicates that you are unconcerned about any letters in between. Using the prior list of files, a*.txt would match just the following: a.txt a_very_long_name.txt Use the expression [Aa]*.txt to get files that begin with an uppercase A or a 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

114 

lowercase a and conclude with.txt. The following files would be matched by this expression: a.txt a_very_long_name.txt A_FILE_NAME_WITH_UPPERCASE_LETTERS.txt You can use the star many times, such as in the expression a*v*.txt. In the sample list of files, this expression would only match one file: a_very_long_name.txt Each software on MS-DOS must support wildcards on its own. A small number of wildcard expressions are supported by a few DOS commands, such as DIR. With Unix and Linux, however, the shell supports wildcard expressions so that each programme does not have to. **Using Wildcards** The ls command might help you understand how wildcard expressions work. For example: $s/// t $ /usr/lib/libbz2.a /usr/lib/libkudzu_loader.a /usr/lib/libz.a /usr/lib/libkudzu.a /usr/lib/libmusicbrainz.a /usr/lib/libzvt.a **How It Works** The ls command in this example lists files in the /usr/lib directory, which has a large number of files, the majority of which begin with the lowercase letter l. (short for library). In this scenario, the shell will expand the wildcard expression to include all files with names that begin with the lowercase letter l, have a lowercase z somewhere in the name, and conclude with.a (a common file-name extension for libraries). You can mix and match expressions like this: 

# **Notes** 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

115 



<!-- Start of picture text -->
$ 1s /usr/lib/1*[Az]*<br>/usr/lib/libbz2.a /usr/lib/libkudzu_loader.a Notes<br>/usr/lib/libbz2.so /usr/lib/libmusicbrainz.a<br>/usr/lib/libbz2.so.1 /usr/lib/libmusicbrainz.so<br>/usr/lib/libbz2.so.1.0.2 /usr/lib/libmusicbrainz.so.2<br>/usr/lib/libFLAC++.so.2 /usr/lib/libmusicbrainz.so.2.0.1<br>/usr/lib/libFLAC++.so.2.1.2 /usr/lib/lib0ggFLAC++.so.0<br>/usr/lib/libFLAC.so.4 /usr/lib/libOggFLAC++.so.0.0.4<br>/usr/lib/libFLAC.so.4.1.2 /usr/lib/libOggFLAC.so.1<br>/usr/lib/libkdeinit_kaddprinterwizard.la /usr/lib/libOggFLAC.so.1.0.2<br>/usr/lib/libkdeinit_kaddprinterwizard.so /usr/lib/libz.a<br>/usr/lib/libkorganizer_eventviewer.la /usr/lib/libz.so<br>/usr/lib/libkorganizer_eventviewer.so.1 /usr/lib/libz.so.1<br>/usr/lib/libkorganizer_eventviewer.so.1.0.0 /usr/lib/libz.so.1.2.1.1<br>/usr/lib/libkorganizer.la /usr/lib/libzvt.a<br>/usr/lib/libkorganizer.so.1 /usr/lib/libzvt.so<br>/usr/lib/libkorganizer.so.1.0.0 /usr/lib/libzvt.so.2<br>/usr/lib/libkudzu.a /usr/lib/libzvt.so.2.2.10<br>This command displays a list of files in the /usr/lib directory that begin with a<br>lowercase l and end with an uppercase A or a lowercase z. This phrase, unlike the<br>previous one, does not require the file to finish in.a, or any other extension for that<br>matter.<br>Inside the square brackets, you can use more than two letters. Consider the<br>following scenario:<br>s[z]×//n/ I $<br>/usr/lib/libBrokenLocale.a /usr/lib/libkudzu_loader.a /usr/lib/libSDL_mixer.a<br>/usr/lib/libbz2.a /usr/lib/libmusicbrainz.a /usr/lib/libSDL_net.a<br>/usr/lib/libIDL-2.a /usr/lib/libSDL.a /usr/lib/libz.a<br>/usr/lib/libIDL.a /usr/lib/libSDL_image.a /usr/lib/libzvt.a<br>/usr/lib/libkudzu.a /usr/lib/libSDLmain.a<br> This example lists all files in /usr/lib that begin with the letter l, end with.a, and<br>contain an uppercase A, F, L, or lowercase z in their names.<br>The ? Wildcard<br>The question-mark expression,?, matches exactly one character, whereas the star<br>expression matches all or nothing. To narrow down a huge list of file names to a few,<br>you may need to use the question mark.<br>In addition, while working with dot files, the question mark comes in handy. Dot files<br>and directories are those that begin with a period, or dot. Dot files are generally hidden<br>on Unix and Linux systems. Unless you specifically ask for dot files, the ls command for<br>example, will bypass them.<br>A major issue with dot files and wildcard expressions is that the current directory<br>has a single period (.) and the parent directory has two periods (..), which poses a<br>major problem when using a wildcard expression like.* to list all files that begin with<br>a dot. The shell can simply treat all files in the current directory as having a name that<br>starts with./, as in./a.txt. ../file name, such as../a.txt, can also be used to access files in<br>the parent directory.<br>Use the question-mark syntax if you only want to look at dot files and directories.<br>In this situation, you can start with all files with names that begin with a period and<br>include at least two additional characters, removing the. and.. directories. Consider the<br>following scenario:<br>(c) Amity University Online<br><!-- End of picture text -->

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

116 

$ ls .??* **Notes** Hundreds of files matching this expression are likely to exist on a normal Linux machine. (By default, Mac OS X computers have significantly fewer dot files and directories.) You can improve expressions after you have a clearer sense of what files are available. Consider the following scenario: $ 1s .j* .jedit: abbrevs jars modes recent.xml activity.log jars-cache perspective.xml session dtds jtidy PluginManager.download settings-backup history macros properties startup .jpi_cache: file jar This command displays all files that begin with the letter.j, or all files in a directory that begins with the letter.j. **2.2.11 Listing Files, Hidden Files** The ls command displays the contents of the disk’s files and folders. The files and directories are presented in alphabetical order by default. If no directory name is supplied, the list of files and directories in the current working directory will be displayed. **Syntax:** $ ls -[options] Options Syntax Description -x 1s -x Shows files in multiple columns (default) -F 1s -F Shows files and directories, files have / as suffix -r 1s -r Shows files sorted in reverse alphabetical order -R 1s -R Shows the recursive listing, that is, files of directories as well as subdirectories are also displayed -a 1s -a Shows all the hidden and visible files; hidden files start with a dot (.) -d 1s -d directory_name Shows only the directory name instead of listing its content; used with -I option to know the status of the directory -1 1s -1 Shows files in the long-listing format (shows seven attributes of a file, that is, file permissions, number of links, owner, group, size, date and time, and file/directory name) -t 1s -t Sorts files by modification time; the latest file is on the top -u 1s -u Sorts files according to the last access time, starting with the most recent file -i 1s -i Shows inode number of all the files We can also utilise wild-card characters when listing and searching for files and folders. These characters aid in the discovery of files and directories that start with a specific character(s), have a specified character(s) or a range of characters in their names, or have names of a specific length, among other things. They make it simple and quick to find the files and directories you’re looking for. Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

117 

**Notes** 

For the purposes of understanding these options, assume that when we run the ls command in the current directory, we get a list of the following files and directories: 

$ls 

courses 

notes.txt 

programs.doc 

university .. We may use the following command to get all the files that start with a given character. **Syntax :** $ ls charactername* Here, * represents 0 or more occurrences of any character. **Example** We can use the following command to get a list of all files that start with the letter n. $ ls n* notes.txt We give the command in the following form to get all the files in a particular region that start with a certain character. Syntax: $ ls [c1-c2]* The beginning and ending characters of the range are represented by c1 and c2, respectively. **Example** We may use the following command to get all the files that start with the letters a through d. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

118 



<!-- Start of picture text -->
$ ls [a-d]*<br>Notes<br>courses<br>Similarly, we may acquire the needed files by using the wild-card character?, which<br>signifies a single character. For example, if we want to collect all the files that start with<br>character a and have three characters, we can use the command:<br>$ ls a??<br>We will not obtain anything as the output because none of the files fit these<br>conditions (assuming no filename exists that is three characters long and begins with<br>character a).<br>We can use the following command to acquire all the files that start with the<br>character a and end with any digit:<br>$ ls a[0-9]*<br>As we can see, no file in our list of folders begins with the letter a and is followed<br>by a digit, hence no output is generated.<br>We may receive the following output if we use the –l option for long listing:<br>$1s -1<br>--J--JXJ-- 2 chirag it 48 Nov 11:31 courses<br>-rw-rwxr-- 1 chirag it 669 Dec 09:15 notes.txt<br>-rwxrwxrwx 1 chirag it 1560 Nov 11:21 programs.doc<br>-rwxr-xrw- 2 chirag it 65 Dec 05:10 university<br>File permissions, number of links, owner, group, size, date and time, and file/<br>directory name are among the seven attributes presented.<br>We use the –a option to see all files, including those that are hidden. The following<br>is the result:<br>$1s -al<br>-rwxr--r-- 2 chiragit 80 Nov 11:31<br>-rwxr--r-- 2 chiragit 72 Nov 11:31<br>-rwxr--r-- 1 chiragit 210 Nov 11:31 .profile<br>-rwxr--r-- 2 48 Nov 11:31 courses<br>chiragit<br>-rw-rwxr-- 1 chiragit 669 Dec 09:15 notes.txt<br>-rwxrwxrwx 1 chiragit 1560 Nov 11:21 programs.doc<br>-rwxr-xrw- 2 chiragit 65 Dec 05:10 university<br>Note: Filenames that begin with the dot (.) are considered hidden files in Unix.<br>The names of files and directories are ordered alphabetically by default. We may<br>use the –t option to arrange them by modification time; the most recently produced file<br>is presented first.<br>Amity Directorate of Distance & Online Education<br>(c) Amity University Online<br><!-- End of picture text -->

**Unix Operating System and Shell Programming** 

119 

$1s -1t **Notes** -rwxrwxrwx 1 chirag it 1560 Nov 11:21 programs.doc -rwxr--r-2 chirag it 48 Nov 11:31 courses -rwxr-xrw2 chirag it 65 Dec 05:10 university -rw-rwxr-1 chirag it 669 Dec 09:15 notes.txt We can use the I option to acquire the inode number of the provided file, as illustrated here: $ ls –li programs.doc 39984 -rwxrwxrwx 1 chirag it 1560 Nov 11:21 programs.doc The inode number for the file programs.doc is 39984. **2.3 Standard Input/Output** Stream is an intriguing mechanism in Unix. Streams are nothing more than a collection of bytes. A file is made up of a series of bytes, as you may recall. As a result, the distinction between a stream and a file is blurred. There are three types of streams in Unix, each of which consists of files that serve as communication channels between an input source and a command, as well as a command and a destination. Standard input, standard output, and standard error are the three types of standard input, output, and error. **2.3.1 Introduction to Redirection** A programme takes its input via standard input from any one source, the keyboard being the default source, and sends its output via standard output to any one destination, the display screen being the default destination, as stated in the previous section. It is possible to change the source, which is where a programme receives its input, as well as the destination, which is where the programme sends its output. Redirection is a mechanism for changing the input source and/or output destination. The following operators are used to do redirection in Unix. 1. < input redirection. 2. > output redirection. 3. >> output redirection with appending. 4. | connecting the output of one command as input to another command. Using the (less than) operator, the input source is redirected (to something other than the default, which is the keyboard). The > (greater than) or >> (twice greater than) operators are used to redirect the output destination. The shell prefixes the redirection operators and > with the file descriptors 0 and 1, respectively. When the file descriptor 2 (which represents the standard error file) is necessary, it must be indicated explicitly. A program’s output can be redirected using the > or >> operators. The usage of > causes destination files to be overwritten. The current output will be appended to an 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

120 

existing file when >> is used. If the destination file does not exist, it is created in either scenario. It’s vital to remember that redirections are handled by the shell. The input has been diverted from a file called sample in the following example. The file name is not displayed because the shell (not the command) accesses the file. $wc< sample 3 20 103 $ The output has been routed to a file called newsample in the following example. $wc sample >newsample $ In a single command line, you can use both the <and > redirection operators. Despite the fact that such combinations are possible, the sequence in which the input and output files are provided is not limited, as illustrated in the following example. $wc< sample >newsample Or $wc>newsample< sample Or $ >newsample< sample wc When commands like the ones listed above are issued, the input redirection operator will be handled first, followed by the > operator. This is because the <operator takes precedence over the > operator in such situations. By explicitly forwarding errors or messages to the file descriptor 2, as illustrated in the following example, errors or messages can be kept entirely in a file. $cat sample 2>errorfile Or $cat sample 2>>errorfile It should be noted that there should be no blanks between the file descriptor and 

# **Notes** 

It should be noted that there should be no blanks between the file descriptor and the redirection operator whenever file descriptors are used in a command line. As a result, there is no blank between 2 and > in the first case and 2 and >> in the second case in the aforementioned example. 

In the first case, the value is between 2 and >>, while in the second case, the value is between 2 and >>. Here are a few more illustrations. The concept of redirection can be better understood by looking at these illustrations. 

1. $wc sample 

- 3 20 103 sample 

$ 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

121 

**Notes** 

The input file name has been specified manually in this case, while the output file has been selected by default. The filename sample is presented as normal when the wc command opens the file. 

|<br>2. $wc<br>|
|---|
|<br>I am the wc command<br>|
|<br>I count characters, words and lines<br>With options I can also make selective count<br><ctrl-d>|
|<br>3 18 100|
|<br>$|



No unique input filename has been utilised in this example. As a result, it obtains its input from the keyboard, which is the default standard input. The input has been taken as whatever is written in at the terminal till a new line is entered in. By default, the output file has been taken. The output does not include the filename. This is due to the fact that the shell has already opened the file (not the command). 

its input from the keyboard, which is the default standard input. The input has been taken as whatever is written in at the terminal till a new line is entered in. By default, the output file has been taken. The output does not include the filename. This is due to the fact that the shell has already opened the file (not the command). 3. $cat conf > meetings $ The contents of the conf file are copied into the meetings file in this example. The meetings file is generated if it does not already exist. If a file named meetings already exists, it will be rewritten. 4. $cat conf >> meetings $ If the meetings file already exists, the contents of the conf file are appended to it. The meetings file will be generated if it does not already exist. **2.3.2 Redirecting Input** The input redirection operator, the <(less than) sign, is used to redirect standard input. Syntax :command<input_file The name of the file from which the data will be sent to the command for computation purposes is input file. **Examples** (a) $ sort < kk The sort command in this example takes a stream of bytes from the file kk as input. Input and output redirection operators can also be combined. (b) $ sort < kk > mm Nothing will appear on the terminal screen when you run the command; instead, the contents of the file kk will be sorted and delivered directly to the file mm. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

122 

# **Notes** 

linuxtechi@localhost:~$ ls /usr/bin > command.txt 2>&1 

There are three elements to Above Command. 

- The command performed is ls /usr/bin, and 

- the output of the ls command is redirected to command.txt. 

- 2>&1 redirects the output of file descriptor 2 (stderr) to the same place as file descriptor 1 (stdout). 

#### **Example: 2** 

linuxtechi@localhost:~$ ls /usr2222/bin > command.txt 2>&1 

**2.3.3 Redirecting Output and Error** We can redirect standard error in addition to redirecting standard input and output for a script or procedure. Despite the fact that standard error is sent to the same location as standard output - the shell window or terminal. There are excellent reasons for treating stdout and stderr separately. The main reason for this is that while we can redirect the output of a command or instructions to a file, you have no way of knowing if an error happened. Separating stderr and stdout allows you to see the error message on your screen while still writing to a file. The output redirection operator is used to redirect output (from a command) that would normally be sent to a terminal to a file. Output redirection is the process of redirecting output from its default destination. The ‘>’ operator in shell commands must be used to redirect the output. The output redirection operator is represented by the ‘>’ symbol, and it can be used to redirect the output of any command to a file rather than the terminal screen. Syntax to redirect stderr from a command to a file. # command_options_and_agruments 2>output_file. The 2 in 2> refers to the file descriptor 2, the descriptor number for stderr. Example: linuxtechi@localhost:~$ lsash /usr/bin 2> commands-error.txt linuxtechi@localhost:~$ cat commands-error.txt No command ‘lsash’ found, did you mean: Command ‘sash’ from package ‘sash’ (universe) lsash: command not found Redirecting both Standard Output and Standard Error To redirect standard error to the same location as standard output, use the 2>&1 syntax. **Example: 1** 

Amity Directorate of Distance & Online Education 

123 

**Unix Operating System and Shell Programming** 

**Notes** 

linuxtechi@localhost:~$ more command.txt 

ls: cannot access /usr2222/bin: No such file or directory 

Note that the preceding example implies that your system lacks the “/usr2222/bin” directory. 

#### **Redirecting Both stderr andstdout at Once** 

linuxtechi@localhost:~$ ls /usr2222/bin &> command.txt 

linuxtechi@localhost:~$ more command.txt 

ls: cannot access /usr2222/bin: No such file or directory 

The command ls is used in the above command, the parameter to the ls command is /usr2222/bin, and ‘&> command.txt’ redirects both stdout and stderr to a file named command.txt. **Appending To Files** Use the ‘>>’ operator to redirect a command’s output but append it to a file if one exists. The following is the syntax: # Command >>file_to_append. **Example:** linuxtechi@localhost:~$ uptime >> sysload.txt linuxtechi@localhost:~$ uptime >> sysload.txt linuxtechi@localhost:~$ uptime >> sysload.txt linuxtechi@localhost:~$ more sysload.txt 11:49:17 up 1:22, 3 users, load average: 0.28, 0.12, 0.11 11:49:28 up 1:22, 3 users, load average: 0.40, 0.15, 0.12 11:49:36 up 1:23, 3 users, load average: 0.33, 0.14, 0.12 **Truncating Files:** By eliminating the instruction before > operator, we can utilise a shorthand syntax for truncating files. The following is the syntax: # >file_name We can also use an alternate format with a colon : # :>file_name If the file does not exist, both of these command-less commands will create it and truncate it to zero bytes if it does. linuxtechi@localhost:~$ ls /usr/bin > command.txt linuxtechi@localhost:~$ ls -l command.txt 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

124 

# **Notes** 

You might also want to avoid accidently overwriting a file and erasing vital information. 

A database of groups is managed by the system administrator. Each group has a name and is made up of a list of users (such as ugrads, general or proj). The reason for having groups is that they can be used to indicate how access to software or data is controlled. Each user belongs to one or more groups, and each file is assigned to one of them. Each user has a group that is the default group for new files they generate at any given time. 

Each group has a distinct name as well as a distinct number (its group-id or GID). The command id (‘identifier’) is used to query the database, and it displays the user’s name, as well as the names and numbers of the groups to which they belong, as well 

-rw-rw-r-- 1 linuxtechilinuxtechi 19713 Dec 2 12:18 command.txt linuxtechi@localhost:~$ > command.txt linuxtechi@localhost:~$ ls -l command.txt -rw-rw-r-- 1 linuxtechilinuxtechi 0 Dec 2 12:18 command.txt **Sending Output to Nowhere Fast** In some cases, you don’t only want to redirect the output of a command; you also want to toss it away. This can be accomplished by sending the output of a command to the null file “/dev/null.” As if /dev/null were a black hole star, the null file absorbs all output delivered to it. linuxtechi@localhost:~$ ls /usr/bin > /dev/null **2.4 Unix Permissions** Defining access permissions for existing files and directories, setting default permissions for newly created files and directories, altering ownership of files, and sharing files among groups are all activities that advanced Unix commands help us with. In the Unix system, data is stored in files. We can limit or allow access to this data by restricting or allowing access to the files that contain it. Ordinary, directory, and special files are the three categories of Unix files. To avoid any unintentional changes, we can employ file permissions. We can keep the ability to read the files but limit the ability to write to them. In a multi-user scenario, we can also prevent other users from reading our files. **2.4.1 Concept of User and Group Permissions and Its Dependencies** Other users should not be able to read some of the data you save on the machine. Other students should not read your programming assignment if you are doing one for your class. It may be required to restrict software use to a select group of users if your organisation has purchased software with conditions attached to its use (as is often the case nowadays). You might also want to avoid accidently overwriting a file and erasing vital information. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

125 

as the user’s user-id and current group-id. If you pass id another user’s username as an **Notes** argument, the information for that user will be displayed instead. As an example, id chris uid=145(chris) gid=12(ugrads) groups=12(ugrads),417(proj) shows that user chris belongs to the groups ugrads and proj, both of which have GID values of 12 and 417. Chris is currently assigned to the ugrads group. Also notice that id has assigned a number to chris, specifically 145; each user is assigned a unique number, known as a user-id or UID. The command newgrp (‘new group’) should be used to update your present group-id. This will make the required adjustment when followed by the name of a group of which you must be a member. It will return you to your default group-id as defined in the password file if you give it no arguments. If you’re user chris and want to modify your assigned group to proj so you can manage access to users in group proj when you create new files for example: $ newgrpproj $ id uid=145(chris) gid=417(proj) groups=12(ugrads),417(proj) **File access control** To deal with the circumstances we discussed before, UNIX includes a versatile technique of safeguarding files. First and foremost, each file on the machine categorises the machine’s users into three groups: ● the owner of the file (normally the user who created the file). ● a collection of users ● different users The following access privileges may be granted or refused to each of these groups of users: ● read ● write ● execute. If a file has read permission, it can be viewed at a terminal, printed (if it’s a text file), and so on. The contents of the file can be altered (for example, by an editor), and the file can be rewritten or deleted if it has write permission. That programme can be run if it has execute permission and is a binary or shell script (but copied only if it also has read permission). Later on, an example will be given. The following is how access control is determined. The system initially determines whether the user is the file’s owner, and if so, the owner rights are applied. Otherwise, it tries to determine if the user belongs to the group that owns that file, and if so, it verifies group file permissions. If a user is neither the file owner nor a member of the file’s group, they are classified as other users. As previously noted, the group to which a file has been assigned must be a genuine group that the system administrator has already created. The owner of a file has the ability to change the group to which it has been assigned. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

126 

The notion of access privileges for directories differs from that of ordinary files. **Notes** If a directory has write permission, files can be created or destroyed in that directory. It is possible to inspect the files contained in that directory (using ls for example) if it has read permission; if it has execute permission, it is feasible to cd to it. If you want to allow someone else to run one of your commands from that directory but don’t want them to know what else you have, create a directory with execute but not read permission. Use ls to determine a file’s access privileges. Consider the user chris, who has six files in his home directory (including two subdirectories). The following output can be seen by entering ls -l (‘long’): total 561 -rw-r--r-1 chris ugrads 122 Dec 21 18:40 myfile drwxr-xr-x 2 chris general 512 Dec 22 14:55 dir1 drwx-----2 chris general 512 Dec 22 14:55 dir2 -rw-r----1 chris proj 9912 Nov 22 17:55 prog.c --X-x2 chris general 147 Dec 22 17:56 foo -r-x2 chris general 147 Dec 22 17:56 bar In fact, ls -l will show you the majority of the information you’ll need about files in your daily job. The output should be in the following format: -rw-r--r-1 chris ugrads 122 Dec 21 18:40 myfile access links owner group size last change name The access privileges are displayed as a 10-character string. The first character is usually a d or a -, which indicates whether the file is a directory or a regular file. Other values are available, which we will examine later. The access privileges for the owner, the group, and others are described by characters 2–4, 5–7, and 8–10, respectively. The read, write, and execute privileges have been granted or denied for each of these three-character substrings. The first character for read privilege will be r, otherwise -; the second character for write privilege will be w, otherwise -. Finally, the third will be x if execute privilege and - otherwise. For example, anyone can read file myfile above, but only Chris can write to it (that is, change the contents of the file in any way). Chris is the only one who can write to the file prog.c, but everyone in the group proj can read it. Chris can read and execute the file foo, but no one else has access to it. Chris also can’t write to it — this isn’t always a problem; denying oneself write access to a file can help you avoid mistakenly deleting it if it contains sensitive information. If you don’t have write permission on a directory, you won’t be able to remove or create new files in it. However, files with write permission in that directory can have their contents modified. The following is the rest of the information provided by ls -l. Following the number of links to a file, the owner of the file and the group to which the file is now assigned are 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

127 

printed. The file’s size in bytes is next, followed by the date and time the file’s contents **Notes** were last modified. The file’s name appears at the end of the line. **2.4.2 Changing, Setting Permissions** The umask command sets the default permissions for newly created files. Syntax umaskugo The permissions that we don’t want the user, group, or others to have for the new files are denoted by the letters u, g, and o. Yes, you read it correctly: umask is used to remove rights from the three types of system users—user (owner), group, and other— for future files, not to issue them. To further understand this, let’s use the touch command to create an empty file called Amit and then try to list it. **Example** $ touch chirag $ 1s -1 chirag -rw-r--r-1 mce it 26 0ct 27 10:12 chirag This file has a permission of 644. When we create a file, Unix determines the default permissions based on the value stored in a variable called umask. The permissions to mask or hide, that is, the permissions that we want to refuse, are defined by umask, which stands for user file creation mask. Umask’s current value can be easily found by typing umask and then pressing the Enter key. $ umask 0022 Note: If a directory does not have an execute permission we will never be able to enter data into it. The first 0 denotes that the number after it is an octal number. The permissions to be denied to the owner, group, and others are denoted by the three digits following the first zero. This signifies that no permission is granted to the owner but write permission (2) is denied to the group and others. Unix thinks that the permissions for a file should be 666 whenever it is created. However, because our unmask value is 022, Unix subtracts it from the default systemwide permissions (666) to arrive at a result of 644. The permissions for the file that we create are then set to this value. This is why the file Amit’s permissions were 644 or rw-r—r— Similarly, a directory’s system-wide default permissions are 777. This means that the permissions for a directory we create will be 777 022, or 755. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

128 

To change umask value: **Notes** $ umask 342 This ensures that any new file we create from now on will have the rights 324 (666 - 342), and any new directory we create will have the permissions 435 (777 -- 342). **2.4.3 Changing Permissions** chmod stands for change mode, and it’s a command for changing file and directory access permissions. Only the owner or super user has the ability to change file access permissions. **Syntax** chmod [option] mode files Option here refers to the elements listed in the table below: **Table: A brief overview of the chmod command’s options** Option Description u Represents User or the owner of the file g Represents Group 0 Represents Other A Represents all (User, Group, and Other). It is the default option + Adds access permission Removes access permission = Assigns permission to u, g, o, or a The term mode refers to the three types of access permissions listed in the table below: Mode Description r or 4 Represents read permission w or 2 Represents write permission x or 1 Represents execute permission **Examples** (a)  $chmod 751 a.txt This command grants user (i.e., owner) permission 7, 5 to group, and 1 to other. Permission 7 indicates 4(r) + 2(w) + 1(x), which means the user has read, write, and execute permissions for the file a.txt. Similarly, the group members have 4(r) + 1(x) permissions for the file a.txt, which means they can read and execute it but not write to it. The other users, on the other hand, can only run the file. Refer to Figure given below for the output of the chmod command on the file a.txt. (b) $chmod 760 a.txt 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

129 

This command grants the user (or owner) of the file a.txt permissions 7, 4(r) + 2(w) **Notes** + 1(x), i.e., read, write, and execute permissions for the file a.txt. Permissions 6, 4(r) + 2(w), or read and write permissions, are assigned to the file’s group members, while 0 or no permissions are assigned to other users. The other users are unable to view, write, or execute the a.txt file. The output of the chmod command on the file a.txt $ chmod 751 a.txt $ ls -al a.txt -rwxr-x--x 1 bintu None 21 Dec 30 19:10 a.txt $ chmod 760 a.txt $ 1s -al a.txt -rwxrw---- 1 bintu None 21 Dec 30 19:10 a.txt $ chmod o+r a.txt $ ls -al a.txt -rwxrw-r-- 1 bintu None 21 Dec 30 19:10 a.txt $ chmod u-x,g-w+x,o+wx a.txt $ 1s -al a.txt -rw-r-xrwx 1 bintu None 21 Dec 30 19:10 a.txt $ chmod u=rwx,g=rx,o=x a.txt $ 1s -al a.txt -rwxrw-x--1 bintu None 21 Dec 30 19:10 a.txt $ chmod u=w a.txt $ ls -al a.txt --w-r-x--x 1 bintu None 21 Dec 30 19:10 a.txt The chmod command on file a.txt produced the following output. (c)  $chmodo+r a.txt This command grants read permission to the file a.txt other members. Other permissions that already exist are unaffected. The output of the chmod command on the file a.txt (d) $chmodu-x,g-w+x,o+wx a.txt It removes the user’s (i.e., owner’s) execute permission, removes the group members’ write permission, adds execute permission to the group members, and adds write and execute permissions to the other users. The permissions that are currently in place are not changed. The output of the chmod command on the file a.txt Note: There should not be any space after the comma (,) or while specifying permissions of the user, group, and others in the command. (e) $ chmod u=rwx,g=rx, o=x a.txt 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

130 

# **Notes** 

There are two sorts of links: hard links and soft links, often known as symbolic connections. The link information of a file can be accessed by running the ls command with the –l option to get a long list of its properties. The paragraphs that follow provide a quick overview of these links. 

### **2.5.2 Types of Links** 

#### **Hard Links** 

In Unix, many users can access the same file, each with their own filename. The link value will be 2 if the file contains two names, 3 if the file has three names, and so on. Using the ln command, a new filename can be linked to an existing filename, which can then be connected to its physical file on the disc. The two files are connected using 

This command grants u, the user or owner of the file, the permissions rwx, which means read, write, and execute. It also gives the group members of the file rx, which means read and execute permission, and the other users x, which means execute permission. Permissions granted to users, groups, and other members in the past will be deleted. The output of the chmod command on the file a.txt (f) $ chmod u=w a.txt This command gives the user, who is the owner of the file a.txt, write permission. Permissions previously granted to the user will be revoked. Permissions granted to the group and other users will not be affected. The output of the command can be seen in Fig. The output of the chmod command on the file a.txt **2.5 Unix Links** When the source of the link (what is being linked to) is moved or withdrawn, these links act differently. Symbolic links are not changed (they simply carry a string that is the target’s path name); hard links, on the other hand, always refer to the source, regardless of whether it is moved or eliminated. Let’s say we have the file a.txt. If we make a hard link to a file and subsequently remove it, we can still use the hard link to access the file. However, if we make a soft link to a file and then remove it, we won’t be able to access it through the soft link, and the soft link will become dangling. Hard links, on the other hand, raise a location’s reference count, whereas soft links serve as a shortcut (like in Windows) **2.5.1 File Links** A file can have many names, and having multiple filenames is one of the reasons for having multiple filenames. For example, if a file has numerous names and one of them is accidently or otherwise erased or deleted, the file will still be available under another name. Another reason to have various filenames is in circumstances when several people from different places work on the same file (which ensures consistency in the contents) and use distinct filenames. There are two sorts of links: hard links and soft links, often known as symbolic 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

131 

the ln command, as illustrated below, if trial is an existing filename and test is another name for the same file. **Notes** ● Because each hard linked file has the same Inode value as the original, they all correspond to the same physical file. Although hard links are unable to cross various file systems, they are more flexible and remain linked even if the originating or linked files are relocated throughout the file system. ● The ls -l command displays all of the links, with the number of links displayed in the link column. ● The contents of the links are the actual files. ● Removing a link reduces the number of links, but has no effect on other links. ● Even if the original file’s filename is changed, the hard links continue to function effectively. ● To avoid recursive cycles, we can’t build a hard link for a directory. ● If the original file is deleted, the link will still display the file’s content. ● The size of any hard link file is the same as the original file, and if the content of any hard link changes, the size of all hard link files changes as well. ● Hard links have the disadvantage of not being able to be made for files on various file systems or for particular files or directories. $ ln trial test $ A comprehensive list of both of these linked files, as well as their inode values, is provided below for both observation and verification. Physical files are linked to their names via inodes, as previously mentioned. $ ls -il trial test 1372-rw-r--r-- 2 mgvcsd 568 Nov 01 08:53 trial 1372-rw-r--r-- 2 mgvcsd 568 Nov 01 08:53 test $ The inode numbers of both linked files are the same, as can be seen in the preceding listing. The link values are also the same. Both filenames are directly connected to the same physical file because their inode numbers are the same. The link value 2 denotes that the file has two links, one to this filename (which shows at the very top of the listing) and the other to another filename. It’s worth noting that all of the connected files have the same status. It’s not as if one file has the data while the other does not. Hard links are links that have the same inode number, allow numerous names to be used, and hence allow several users to work on the same physical copy of a file. The benefit of hard links is that any changes or adjustments made by one user will affect the other user as well. As a result, the file will be consistent across all users. The names and addresses file of a large organisation, on which more than one individual will be working, is a good example of this. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

132 



<!-- Start of picture text -->
Amity Directorate of Distance & Online Education<br><!-- End of picture text -->

When one of the files in a collection of linked files is destroyed with the rm **Notes** command, the link is de-linked or cutoff; the physical file remains unchanged. Only when the link value is 0, that is, when the last link is eliminated, is the physical file erased. The following are two significant drawbacks of hard links: ● Links between directories are not possible. ● Files across two separate file systems cannot be connected. **Symbolic Links** Symbolic links are used to overcome the limitations of hard links. Soft links, also known as symbolic linkages, were first introduced in BSD Unix. These symbolic connections are similar to Windows 95 and NT shortcuts. Symbolic links are files that contain the original file’s pathname. The inode numbers of these linked files will differ since symbolic links are also files. As a result, a symbolic link is a file that serves as a placeholder for the contents of another file. Symbolic linkages are created with the ln command and the –s option. When using soft links to access a file, the Unix system uses the pathname stored in the link file. $ ln –s trial inspect ; $ ls –li trial inspect 1372 -rw-r--r-- 1 mgv csd 568 Nov 11 13:10 trial 8975 lrwxrwxrwx 1 mgv csd 4 Nov 11 13:15 inspect → trial $ The inode numbers of files linked using symbolic links are different, the file type of the link file is l, the size of the link file is simply 4 bytes, which is enough to carry a pathname, and the link value of either of the files is not affected, as can be seen in the preceding listing. The original file is obviously more significant than the link file in the case of symbolic links. The symbolic link will refer nowhere if the original file is removed first. Symbolic links make it easier for a logical directory tree to accommodate files from multiple computers connected by a network. As a result, one of the most prevalent applications of symbolic connections is on the internet. ● A soft link is comparable to the Windows operating system’s file shortcut capability. Each soft linked file has its own Inode value pointing to the original file. Any changes to the data in one file are reflected in the other, much like hard links. Although soft links can be linked across various file systems, the soft linked file will not work if the originating file is removed or transferred (called hanging link). ● The ls -l command displays all links with the first column value l? pointing to the original file. ● The path to the original file is contained in Soft Link, but not the contents. ● Removing the soft link has no effect, but removing the original file causes the link to become a “dangling” link that refers to an invalid file. ● A directory can be reached via a soft link. ● The name of the file for which the soft link is established determines the size of the soft link. For example, if the file’s name is file1, the soft link’s size will be 5 bytes, which is the same as the size of the original file’s name. 

**Unix Operating System and Shell Programming** 

133 

- If the original file’s name is changed, all soft links to that file become dangling, **Notes** 

- meaning they are no longer useful. 

- ● Link files from different file systems: Only symlinks/soft links can be used to link files across different file systems. 

- **2.5.3 ln Command** The ln command creates links between files using the command line. It allows you 

- to create both hard and symbolic links to data stored on disc. Syntax: ln [OPTION]... [-T] TARGET LINK_NAME   (1st form) ln [OPTION]... TARGET... DIRECTORY     (2nd form) ln [OPTION]... -t DIRECTORY TARGET...  (3rd form) In Linux, the ln command is used to create hard and soft links for files. Let’s take a 

- look at each of the three types one by one. 1st Form: This form is straightforward; you must provide the following information 

- for the source file and the destination link name: deepcompute@rangeesh:~/geekexample$ ls program1.py deepcompute@rangeesh:~/geekexample$ # I have a python file for which i am gonna create a link. deepcompute@rangeesh:~/geekexample$ cat program1.py print("Hello World !") deepcompute@rangeesh:~/geekexample$ # I have shown the contents of the file above ! deepcompute@rangeesh:~/geekexample$ # creating link deepcompute@rangeesh:~/geekexample$ ln program1.py linkfile.py deepcompute@rangeesh:~/geekexample$ python3 linkfile.py Hello World ! deepcompute@rangeesh:~/geekexample$ ls -lhr total 8.0K -rw-r--r-- 2 deepcompute deepcompute 23 Jan 30 14:57 program1.py -rw-r--r-- 2 deepcompute deepcompute 23 Jan 30 14:57 linkfile.py deepcompute@rangeesh:~/geekexample$ ls -lahr total 16K -rw-r--r-- 2 deepcompute deepcompute 23 Jan 30 14:57 program1.py -rw-r--r-- 2 deepcompute deepcompute 23 Jan 30 14:57 linkfile.py drwxr-xr-x 40 deepcompute deepcompute 4.0K Jan 30 14:58 drwxr-xr-x 2 deepcompute deepcompute 4.0K Jan 30 15:00 deepcompute@rangeesh:~/geekexample$ ls -liahr total 16K 12194420 -rw-r--r-- 2 deepcompute deepcompute 23 Jan 30 14:57 program1.py 12194420 -rw-r--r-- 2 deepcompute deepcompute 23 Jan 30 14:57 linkfile.py 12058626 drwxr-xr-x 40 deepcompute deepcompute 4.0K Jan 30 14:58 12194417 drwxr-xr-x 2 deepcompute deepcompute 4.0K Jan 30 15:00 deepcompute@rangeesh:~/geekexample$ | 2nd Form: Here, we must provide a link to the source file and directory; the source 

- file will then be copied to the directory that you specify. Take a look at the sample below. deepcompute@rangeesh:~/geekexample$ # Creating link for a file to directory deepcompute@rangeesh:~/geekexample$ ls dirlink linkfile.py sourcefile.py test_dir deepcompute@rangeesh:-/geekexample$ ln sourcefile.py test_dir/ deepcompute@rangeesh:~/geekexample$ cd test_dir/ deepcompute@rangeesh:~/geekexample/test_dir$ ls example1.txt example2.txt sourcefile.py deepcompute@rangeesh:~/geekexample/test_dir$ # As you see the file will be present in the directory ,When you do a hard link. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 3rd Form: This is where we’ll specify the directory name and a file that will be linked to it. It’s mostly the same as second form. deepcompute@rangeesh:~/geekexample$ ln -t test_dir/ example1.txt deepcompute@rangeesh:~/geekexample$ ls example1.txttest_dir deepcompute@rangeesh:~/geekexample$cd test_dir/ deepcompute@rangeesh:~/geekexample/test_dir$ ;s bash: syntax error near unexpected token deepcompute@rangeesh:~/geekexample/test_dir$ ls example1.txt example2.txt deepcompute@rangeesh:~/geekexample/test_dir$ cd.. deepcompute@rangeesh:~/geekexample$ ls example1.txttest_dir deepcompute@rangeesh:~/geekexample$ cd test_dir/ deepcompute@rangeesh:~/geekexample/test_dir$ ls example1.txt example2.txt deepcompute@rangeesh:~/geekexample/test_dir$ cd .. deepcompute@rangeesh:~/geekexample$ls example1.txt test_dir deepcompute@rangeesh:~/geekexample$ rm example1.txt deepcompute@rangeesh:~/geekexample$ls test_dir deepcompute@rangeesh:~/geekexample$cd test_dir/ deepcompute@rangeesh:~/geekexample/test_dir$ ls example1.txtexample2.txt deepcompute@rangeesh:~/geekexample/test_dir$ vim example deepcompute@rangeesh:~/geekexample/test_dir$ vim example1.txt deepcompute@rangeesh:~/geekexample/test_dir$| A hard link is a direct connection to data on a hard drive. This means that data can be retrieved directly via a hard link or the original filename. The hard link and the original file are both direct links to the data on disc. Multiple filenames can be associated with the same data on disc using a hard link. A symbolic link (also known as a soft link) connects to another connection to data on disc rather than directly to the data on disc. A symlink is the sole way to link folders on most operating systems. Symbolic links can be used to link a folder on an external hard drive across file systems. 

134 

# **Notes** 

txt. 

#### **How to create a hard link** 

Pass the entire path of the target file and the link name to the ln command to create a hard link. This results in the creation of a new file that points to the same data on the hard drive as the target file. The following example uses link.txt to link to target. txt. 

ls 

cat target.txt 

target file 

ln target.txt link.txt 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

135 

ls **Notes** target.txt link.txt cat link.txt target file The underlying data on disc is changed when you edit link.txt. As a result, the files link.txt and target.txt are interchangeable. echo “link edit” >> link.txt cat target.txt target file link edit **How to create a hard link in the current directory** Pass the path to the target file or folder to create a hard link in the current directory. A hard link to the target file will be created as a result of this. tree foo bar.txt 1 directory, 1 file 1n foo/bar.txt tree bar.txt foo bar.txt 1 directory, 2 files **How to create a symbolic link** To make a symbolic link, use the -s option with the ln command, then the target file and link name. A file is symlinked into the bin folder in the following example. ln -s ~/code/notes/notes ~/bin/notes ls -l ~/bin/ | grep notes lrwxrwxrwx 1 george users   29 Oct  7 10:07 notes -> /home/george/code/notes/ notes A mounted external disc is symlinked into a home directory in the following example. This makes browsing the external disc within the home directory much easier. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** ln -s /mnt/external-drive ~/mydrive The symlink in the home directory will still exist if the hard drive is unmounted. This is a broken symlink scenario. cd ~/mydrive cd: no such file or directory mydrive **2.6 Process Management in Unix** When you run a programme on a Unix system, the system creates a unique environment for it to run in. This environment provides everything required for the system to run the programme as if there were no other programmes running. A new process is created or started whenever you issue a command under Unix. You began a process when you used the ls command to list the contents of a directory. In simple words, a process is an instance of a running programme. The pid, or process ID, is a five-digit ID number used by the operating system to track processes. A unique pid is assigned to each process in the system. Because all the potential numbers have been used up, pids eventually repeat themselves, and the next pid rolls or starts over. Because Unix employs the pid to track each process, no two processes with the same pid exist in the system at any given time. **2.6.1 Concept of Jobs and Process** The series of instructions sent to a computer from the time a task is initiated is referred to as a job. One or more procedures may be present in a job. You can use the Unix command-line shell to run programmes in the background, allowing you to run numerous processes at once. It can also be used to pause and resume commands that have been paused. Simply append an ampersand to the end of a command line to instruct the shell to run it in the background. To run sleep in the background for example, use the command: $ sleep 60 & [1] 16556 

136 

# **Notes** 

$ 

This command puts the computer to sleep for 60 seconds. The sleep tool just waits for a predetermined amount of time before exiting successfully. The ampersand displays the next command-line shell prompt, which can be used to run other commands right away. 

The following is an example output from the BASH shell. The job number (1 in brackets) is the job number, and the process ID is 16556. The shell, not the sleep command, displays this information. 

Most shells include a jobs command that can be used to display your currently executing shell tasks: 

Amity Directorate of Distance & Online Education 

137 

**Unix Operating System and Shell Programming** 

**Notes** 

$ jobs 

[1]+ Running sleep    60 & 

A command that is executing in the background is not waiting for input from the console, but it may be outputting text to it. In the forefront, a command can have complete interaction. 

Using the built-in fg command, you may bring a work from the background to the foreground. If you have numerous tasks, you can use the fg parameter to specify the job number, like in: 

$ fg 1 sleep 60 

sleep 60 When you bring a command to the foreground, the prompt in your shell does not appear until the procedure is completed, and you cannot run another command until then. By default, the shell allows you to suspend a currently running foreground process by pressing the Ctrl + Z keystroke combination. Practicing job control with the sleep command is a simple way to get started. After running sleep, here’s an example of hitting Ctrl + Z: $ sleep 60 ^Z [1]+ Stopped    sleep 60 $ jobs [1]+ Stopped    sleep 60 $ bg %1 [1]+ sleep 60 & $ Job number one was terminated when the ^Z (Ctrl + Z) keystroke was pressed. Using fg or the built-in bg command, it can be unpaused. bg was used to run it in the background in this case. Shell jobs can be eliminated as well (or signals can be sent to shell jobs). Most shells have a kill command that uses a percent sign to refer to a task number rather than a PID. Kill 1% would for example, send the terminate signal to job number one. If you’re utilising shell jobs, make careful to utilise the percent sign or you’ll send the signal to the wrong process. Signal 18 (SIGTSTP) can be used to suspend a process, while signal 19 (SIGCONT) can be used to un-suspend it: $ sleep 120 & [2] 15695 $ kill -18 %2 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** [2]+ Stopped     sleep 120 $ kill -19 %2 $ jobs [2]+ Running     sleep 120 & netbsd $ **Process** A process is an abstract concept that can be used to explain, comprehend, and govern how a programme in an operating system is executed. A process can be characterised as a programme in progress in its most basic form. Because Unix is a multiuser and multitasking operating system, many programmes from different users or the same user may be running at the same time. The CPU is shared by all of these apps. Every application under execution is assigned specified and equal CPU time slots by the kernel, which constructs or spawns processes for each of them. The kernel assigns each of these processes a unique ID number. These one-of-a-kind numbers, known as process identification numbers or PIDs, are used to identify individual processes. A process is mathematically represented by the tuple (process id, code, data, register values, pc value), where process id (PID) is the unique identification number that is used to distinguish the process from other processes, code is the programme code that is being executed, data is the data used during execution, register values are the values in CPU registers, and PC value is the address in the programme counter from which the programme execution starts or ends. PID’s maximum value is 32767 at the moment. The kernel is loaded into memory and then executed as soon as the system is powered on. The swapper is immediately created as a system process. This process will have a PID of zero (zero). This process 0 starts a new one called init, which stands for initialiser. This init is one of the first programmes to be loaded, and it begins running as soon as the bootstrapping is complete. Init has a PID of one. All following processes on the system are setup or initialised by this init process. Init chooses between single-user and multi-user modes for the user. Init is also in charge of creating log-in procedures. It (process 1) is the progenitor of all other processes on the system and will 

138 

|**Notes**<br>|[2]+ Stopped     sleep 120<br>$ kill -19 %2<br>|
|---|---|
||$ jobs<br>|
||[2]+ Running     sleep 120 &<br>|
||netbsd<br>|
||$|
||**Process**<br>|



The kernel is loaded into memory and then executed as soon as the system is powered on. The swapper is immediately created as a system process. This process will have a PID of zero (zero). This process 0 starts a new one called init, which stands for initialiser. This init is one of the first programmes to be loaded, and it begins running as soon as the bootstrapping is complete. Init has a PID of one. All following processes on the system are setup or initialised by this init process. Init chooses between single-user and multi-user modes for the user. Init is also in charge of creating log-in procedures. It (process 1) is the progenitor of all other processes on the system and will exist as long as the system is operating. 

#### **Parent and Child Processes** 

A process in Unix is responsible for spawning another process. The parent of the freshly produced process, called the child, is a process that spawns another process. When you provide the shell a command like $cat sample.lst, it spawns a process to run the cat command. As a result, the shell sh (ksh or bash) generates another process (cat). The parent process in this case is the shell, and the child process is the cat. A process is said to have been born when a parent process creates or generates a child process. A process is said to be alive as long as it is active. When a process completes its task, it becomes dormant and is said to be dead. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

139 

parent sh sh parent **Notes** child cat cat children grep **Figure: Parent and child processes** When you provide the shell a command like $cat sample.lst | grep lecturer, it creates two processes: one for running the cat programme and another for running the grep programme. The shell process is once again the parent process, with the cat and grep processes as its children. The PIDs of the cat and grep processes, which are children of the same parent, will differ. All child processes will inherit nearly all of their parent processes’ environmental parameters. In general, a parent process waits for its child process to finish its execution—it waits for its kid to die. However, a parent may pass away before their child. In these instances, the child is referred to as an orphan. These orphan processes are usually associated with the init process, which has the PID 1. It’s worth noting that none of the commands create processes. Commands like cd, mkdir, pwd, and others for example, do not create processes. **2.6.2 Process ID; Foreground and Background Jobs** Process ID: Unix/Linux keeps track of processes using a five-digit ID number known as the process ID or PID. A PID is assigned to each process in the system. Each process will be assigned a unique numeric identifier known as the process identification number, or PID. Each process additionally includes a reference to its parent’s PID, commonly known as the parent process id (PPID). **Types of Processes** Interactive processes, non-interactive processes, and daemons are the three general categories of Unix processes. **Interactive Processes—Foreground Processes** Interactive processes are all user processes that are created by users with the shell, act on the users’ commands, and are generally attached to the terminal. Foreground processes are the same as background processes. **Non-interactive Processes—Background Processes** Some processes can be made to run without the use of terminals. Noninteractive processes are those that run without needing to be connected to a terminal. Background processes are another name for these types of processes. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

140 



<!-- Start of picture text -->
Amity Directorate of Distance & Online Education<br><!-- End of picture text -->

**Daemons Notes** Daemons are all processes that run continuously without causing any terminals to halt and wait for specific instructions from the system or the user before acting. Daemons include swapper, init, cron, bdflush, and vhandle. These daemons are created when the system is booted and remain active until the system is shut down. These processes cannot be stopped too soon. **More about Foreground and Background Processes** When you issue a command, the shell parses it, rebuilds it, and then passes it on to the kernel to execute. The shell then sits and waits for the kernel to finish the job. Because the terminal is busy with the command being executed, the user is unable to issue any additional commands during this shell-waiting period. Foreground processes, as previously stated, are commands that bog down the terminal while being executed. The main disadvantage of foreground processing is that no new commands may be issued from the terminal while the previous one is still active. When a currently running process is large and requires a long time to process, this disadvantage becomes substantial. It is possible to run processes without having to use the terminal. Background processes take their input from a file and process it without causing the terminal to pause (non-interactively), then write their output to another file. Sorting a huge database file or using the search command to locate a file in a large file system are examples of jobs that can be executed in the background. **Running a Command in the Background** By ending the command line with an ampersand (&), a command can be made to run in the background (as a background process), as illustrated in the following example. $sort –o student.lststudent.lst& 567 $ The shell prompt $ is immediately followed by the process identifier (PID) number. The PID of the just filed background job is 567 in the example above. Because the shell prompt ($) reappears almost instantly, one can now work at the terminal with ease. Running background processes should be done with caution, as the user may encounter issues in some circumstances. Any of the following factors could be causing any of these issues. ● The background processes’ success or failure is not notified. It is up to the user to figure it out. The identification number is used for this reason. ● The output must be redirected to a file, else the display on the monitor may become jumbled. ● The overall efficiency of the system suffers when there are too many processes running in the background. 

**Unix Operating System and Shell Programming** 

141 

● When some processes are still operating in the background, there is a risk of the **Notes** user logging out. **2.6.3 Suspend and Interrupt a Process** A running programme is referred to as a process or “job” in the shell. A job is typically launched from the command line and continues to run until the application completes its task. While a programme is executing, the shell at the current terminal will not accept any additional commands until the work is finished. A programme that runs in this manner is referred to as “foreground.” By pressing the control key and the “c” key at the same time, you can forcefully terminate a foreground job. “ctrl>-c” or “C-c” can be used to show this. This method of terminating a process can be useful if it is taking an excessive amount of time to complete, if the software crashes or hangs for whatever reason, or if the user does not want the process to finish. Suspending a foreground job is another approach to manage it. By pressing “ctrl>-z” on the controlling terminal, a job can be paused. When this is completed, the shell prints “Suspended” and reclaims control of the terminal, allowing the user to enter more commands. The paused work continues to “run” on the system, but it is effectively frozen until it is resumed. **The Jobs Command** The jobs command can be used to display a list of all jobs currently executing from the current shell. The first column of the report shows the job ID number. The second column displays the job’s current status (Suspended or Running). The third command displays the job’s actual command. > >xclock Suspended > > find /usr -name \*.xpm Suspended > > jobs [1]  - Suspended                     xclock [2]  + Suspended                     find /usr -name *.xpm > > **Restarting a Job** If a job has been suspended, it can be restarted with the command fg. The fg 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

142 

command will bring the suspended work to the front of the queue, allowing it to continue processing. If more than one job is put on hold, the most recent programme will be prioritised. > > find /usr -name \*.xpm | tail -f Suspended > jobs [1]  + Suspended                     find /usr -name *.xpm | tail -f >xclock Suspended >fg xclock **Interrupt Process** The usage of terminals, or keyboards, is one of the most common ways to connect with a system. On these terminals, a certain sequence of keys controls the behaviour of any software now running. We’ve been using it as an example. ● <Ctrl–m>(^m), that is the <RETURN> key to end a command line and execute the command. ● <Ctrl–c>(^c) to interrupt a current process and to come back to the shell. ● <Ctrl–s>(^s) to pause display on the monitor. ● <Ctrl–d>(^d) to indicate end of file and so on. The stty command displays or verifies the settings of various keyboard keys. By executing this command without any parameters, the user can get a quick list of the settings. It must be used with the –a (all) option to see all the settings, as illustrated in the following example. $stty –a speed 9600 baud; ispeed 9600 baud; line = 0(tty); 

# **Notes** 

settings. 

erase = ^?; kill = ^U; eof = ^D; intr = ^C ; stop = ^S; 

echo echoe – – – – – – – – – – – – – – – – – – – – 

$ 

The result provided above is only for demonstration purposes. The terminal speed is 9600 bauds, ^U is used to kill a line, ^D is used to mark the end of a file, everything input at the keyboard is echoed on the display terminal due to echo, backspacing over a character keeps its display, and so on. 

As seen in the samples below, this command can also be used to change the key settings. 

Amity Directorate of Distance & Online Education 

143 

**Unix Operating System and Shell Programming** 

**Notes** 

|$stty –echo<br>|
|---|



|$sttyeof \^a<br>|
|---|



The former command causes the display of characters typed at the keyboard to be disabled. It should be remembered that this is the password handling setting. The usage of <Ctrl–a> ends all standard input after the execution of the latter command. 

It is not advisable to tinker with the terminal settings. This could cause the terminal to malfunction. If the user discovers that the terminal is malfunctioning, he or she can restore sanity to the terminal settings by passing the word sane to stty as a single argument, as illustrated below. 

- $stty sane 

The above command modifies the terminal settings to make them more realistic. **2.6.4 Killing Jobs** There are times when it is desirable to terminate a process prematurely. The following are some of these scenarios: ● When the machine has become unresponsive. ● When a running programme enters an infinite loop. ● When a programme behaves in an unexpected manner. ● When the system’s performance deteriorates due to the presence of too many background processes. Killing is the act of prematurely terminating a process. It’s simple to kill a foreground process. The DEL or BREAK keys are used to accomplish this. The kill command, on the other hand, is used to terminate a background process. The PID of the process to be killed is supplied as an input to this command. The ps command is used to determine the PID if it is unknown. The kill command for example, can be used to terminate a process with the ID 555, as illustrated in the following example. $kill 555 More than one process can be terminated using a single kill command as shown in the following example. $kill 330 333 375            # here 330,     333,    375 are process id’s. When the kill command is used, it sends a termination signal to the process that is being terminated. It broadcasts 15 as its default signal number when used without any options. Many processes ignore signal number 15, which is known as the software termination signal. The shell process sh for example, ignores signal 15. In other words, signal 15 does not guarantee that all processes will be killed. In such cases, signal number 9, the sure kill signal, can be used to forcefully end a process, as seen in the following example. $kill –9 666                # 666 is the id number of the process 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

144 

As seen in the following example, a 0 (zero) as the argument of the kill command **Notes** can be used to terminate all of a user’s processes (excluding his login shell). $kill 0               # kill all the processes except the login shell All processes, including the shell, can be killed with the 9 option and 0 (zero) as the argument, as demonstrated in the following example. $kill –9 0             # kills all processes including the login shell where pid is the process’ unique identifier and signal (optional) is the signal to deliver to the process. The TERM signal, which informs the process to end, is the default signal. Some systems require you to specify the signal numerically, while others enable you to use the signal number or its symbolic designation. [For a list of signal names, use kill -l; regrettably, the listing does not display the name-to-number correlation.] They are, however, in order, so if you can count, you should be able to figure it out. — TOR] After a kill command, a process could still persist. If this happens, use the -KILL or -9 option with the kill command. Almost always, the process will be destroyed as a result of this. However, it prevents the dying process from cleaning up, which may result in inconsistencies in the process’ data. Even after receiving the KILL signal, processes will occasionally refuse to die. The great majority of such procedures can be classified into one of three groups: ● Zombies. In BSD ps displays, a zombie process is indicated as Z status, and in System V as defunct>. When a process exits, it notifies its parent that it is about to die; when the parent acknowledges, the PID is deleted from the process table. A zombie process is one that has had its whole resources freed but has yet to be acknowledged by its parent process. When the parent is absent, init usually takes over, but this does not always happen. Zombies are always deleted the next time the system boots up and have no negative impact on system performance. ● If a KILL signal is issued to a process waiting for unavailable NFS resources (for example, trying to write to a remote file on a crashed system), the process will not die. To terminate such processes, use the QUIT signal (3) or the INT (interrupt) signal (2). ● Before departing, processes wait for a device to finish an operation. This usually entails waiting for a tape to rewind. When a process is killed, all of its progeny are likewise killed. If child processes are blocking or “catching” the signal you’re using, they may not die — albeit, as previously stated, the KILL signal will normally kill those processes. As a result, killing a shell kills all foreground and background processes started by that shell (including other shells). Logging a user out is the same as killing their login shell. This is an effective (though painful) method of recovering from certain types of issues. For example, if a user confuses his editor by mistyping control keys and escape sequences, or if he becomes stuck in an infinite loop that he can’t get out of, destroying his shell will allow him to retake control of the situation, albeit at the expense of some labour. Determine which process is the offending user’s shell using the ps command. Remember that in order to kill another user’s process, you must be a superuser. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

145 

**2.6.5 Changing Password, Exit Notes Changing Password** It is recommended that login passwords be changed at regular intervals to avoid the potential of unwanted access to files. The passwd command is used to change the password. **Syntax** $passwd We will be requested to provide the old password before supplying the new password when we run the passwd command (to confirm that only authorised people are changing the password). Furthermore, the new password should be very distinct from the old one. It should have at least six characters, two alphabets, one numeric character, and one special character. We might get the output given in the following example after running the command. **Example:** $passwd Changing password for Amit Old password: ********* New password: ********** Re-enter new password: ********** We may obtain the following error if the new password and the old password are not substantially distinct from each other: Passwords must differ by at least 3 positions If the two passwords supplied in New password and Re-enter new password are not the same, the following error will occur: They don’t match Try again If the two passwords entered in New password and Re-enter new password are identical, the user’s password will be changed, and we will receive the following confirmation message: Password updated successfully. exit To log out of a Unix system, exit from a shell, or quit from a shell script, use the exit command. Syntax exit Example exit 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

146 

# **Notes** 

   - The ex modecommands :n and :p are used to switch to the next and previous files, respectively. The user has the option of searching for a pattern in either the forward or backward direction. The command /pattern is used to search forward, and the command pattern is used to search backward. These procedures are comparable to those performed with the vi editor while searching for patterns. 

- ● ● 

   - There are two sorts of links: hard links and soft links, often known as symbolic connections. 

   - It’s feasible to change both the source and the destination of a program’s input and output. Redirection changes the input source or output destination. 

   - If you are new to the LINUX operating system and are having problems using the command-line utilities supplied by LINUX, you should first learn about the help command, which, as its name implies, assists you in learning about any built-in command. 

Ctrl-d is a shortcut that is used to log out of the Unix shell. Before closing the Unix system, be sure that all of the open files are saved and closed; otherwise, they may become corrupted. When we exit the shell, the presently executing process or command is usually stopped automatically. **Summary** ● A system administrator is someone who is in charge of configuring and maintaining the Unix operating system. He or she is in charge of ensuring that the Unix system runs smoothly and that the system’s resources are used to their full potential. ● The Linux home directory is a collection of files for a certain user. It’s also called the login directory. The first location you’ll see after signing into a Linux system. “/ home” is generated for each user in the directory. It’s a regular root subfolder. The root directory contains all other directories, subdirectories, and files. It’s indicated by a slash (/). ● Multiple filenames are one of the reasons for having multiple filenames. For example, if a file has multiple names and one is accidentally removed, the file will continue exist under another name. Another reason to use alternative filenames is when multiple persons from different locations work on the same file (ensuring consistency in the contents). ● Absolute and relative pathways exist. Whereas an absolute path refers to the root directory and links to a specific file or directory, a relative path refers to a file or directory in relation to the current working directory. The root directory of an absolute path is denoted by the forward slash. Another difference is that the absolute path of a file or directory does not change, whereas the relative path does. ● The cat command is an abbreviated form of the word concatenate, which meaning ‘combine.’ We may use the cat command to not only create files and view their contents, but also to combine them. When using the cat command, the operator > can be used to join numerous files into a single one. To append to an existing file, use the operator >>.  The ex modecommands :n and :p are used to switch to the next and previous files, respectively. The user has the option of searching for a pattern in either the forward or backward direction. The command /pattern is used to search forward, and the command pattern is used to search backward. These procedures are 

Amity Directorate of Distance & Online Education 

- **Unix Operating System and Shell Programming** 



<!-- Start of picture text -->
147<br><!-- End of picture text -->



<!-- Start of picture text -->
Amity Directorate of Distance & Online Education<br><!-- End of picture text -->

● Meta characters are unique characters that represent something other than themselves. Meta characters are characters that are neither letters nor numerals, **Notes** as a rule. The shell, like grep, sed, and awk, has its own collection of meta characters known as shell wildcards. Shell meta characters can be used to group commands, abbreviate filenames and pathnames, redirect and pipe input/output, and run commands in the background, among other things. ● When an rm command is used to remove a file from a collection of linked files, the link is removed but the physical file remains. In other words, the actual file is only deleted when the last link has a value of 0. ● Links contain the original file’s pathname. Because symbolic links are files, their inode numbers will vary. So, a symbolic link is a file that holds the contents of another file. The ln command with the –s option creates symbolic links. To access a file using soft links, the Unix system uses the link file’s pathname. ● Hard links have two major drawbacks: o Files from two different file systems cannot be linked. Links between directories are not possible. o Symbolic links are used to overcome hard link constraints. They were introduced in BSD Unix as symbolic linkages. These symbolic links are like Windows 95/NT shortcuts. ● This is a fascinating Unix feature. Streams are just a bunch of bytes. As you may recall, a file is made out of bytes. As a result, the line between stream and file becomes hazy. In Unix, there are three sorts of streams: input, command, and destination. ● A programme receives standard input from any source (the keyboard is the default source) and sends standard output to any destination (the display screen is the default destination). ● It’s feasible to change both the source and the destination of a program’s input and output. Redirection changes the input source or output destination. ● The output redirection operator redirects output from a command to a file. Output redirection is the process of rerouting output. Shell commands must utilise the ‘>’ operator to redirect output. The output redirection operator (‘>’) can be used to redirect any command’s output to a file rather than the terminal screen. ● In a single command line, you can use both the <and > redirection operators. Despite the fact that such combinations are possible, the sequence in which the input and output files are provided is not limited ● When you run a programme on a Unix system, the system creates a unique environment for it to run in. This environment provides everything required for the system to run the programme as if there were no other programmes running. A new process is created or started whenever you issue a command under Unix. You began a process when you used the ls command to list the contents of a directory. In simple words, a process is an instance of a running programme. **Glossary** ● exit: Exiting: To log out of a Unix system, exit from a shell, or quit from a shell script, use the exit command. 

**Unix Operating System and Shell Programming** 

148 

● Internal commands: Internal commands are a set of built-in commands that come **Notes** with the shell. Some of them, like cd and echo, don’t create a process and are instead run directly by the shell. These commands are included in the shell and do not need to be downloaded separately. ● External commands: Unix utilities and programmes like cat and ls are examples of external commands. These commands are separated into independent files and stored in various locations. The /bin directory contains regularly used user commands, while the /etc directory contains commands that are only used by system administrators. ● $ mkdir courses: This command creates a directory by the name courses under the current directory ● $ mkdir courses faculty placement: This command will create three directories by the names courses, faculty, and placement. ● Line-continuation characters: We occasionally run across commands that are too long to fit on a single line. The line-continuation character is used to continue such directives in the following consecutive line. The character for line continuation is \ (backslash). ● touch: Use the touch command to create files and adjust time stamps. The term “time stamps” refers to the last time a file was accessed as well as the last time it was updated. ● cp: Copying files: The cp command is used to make a copy of a regular file(s) with a different name. ● mv: Renaming files: The mv (move) command is used to modify a file’s name. Essentially, the mv command copies the file from its current location to another. The link to the previous filename is removed from the directory entry and replaced with a link to the new filename. ● cat: Displaying the contents of a file: This command is frequently used to show the contents of a file. The contents of a file can be displayed on the screen with this command. ● head: Displaying top contents of files: The head command is used to choose a given number of lines from the file’s beginning and display them on the screen. ● tail: Displaying bottom contents of the file: The tail command selects a number of lines from the file’s end and displays them on the screen. ● cal: Displaying calendar: The cal command displays the calender for the month and year supplied. ● file: Determining File Type: This command detects the file type of the provided name, that is, whether it is a file or a directory. To determine the type of a file, the command performs a series of checks or tests on it. ● wc: Counting Lines, Words, and Characters: The wc command is used to determine the number of source code lines in any Unix-based application software. By default, it displays all three counts of a file: characters, words, and lines. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

149 

● Grep: The grep programme looks for lines with the pattern n in a file or files. **Notes** ● Cmp: The cmp command compares two files and displays the line number where the first difference appears. If the files being compared are identical, the cmp command produces no output. ● ls: The ls command displays the contents of the disk’s files and folders. The files and directories are presented in alphabetical order by default. If no directory name is supplied, the list of files and directories in the current working directory will be displayed. ● ln Command: Thiscommand creates links between files using the command line ● Soft links: Soft links are also known as Symbolic Links ● Symlink: A symlink is the sole way to link folders on most operating systems ● Create a hard link: Pass the entire path of the target file and the link name to the ln command to create a hard link. ● Create a symbolic link: To make a symbolic link, use the -s option with the ln command, then the target file and link name. ● < input redirection: Using the (less than) operator, the input source is redirected (to something other than the default, which is the keyboard). ● output redirection: The > (greater than) or >> (twice greater than) operators are used to redirect the output destination. ● >> output redirection with appending: A program’s output can be redirected using the > or >> operators. The usage of > causes destination files to be overwritten. The current output will be appended to an existing file when >> is used. ● umask: This command sets the default permissions for newly created files ● chmod: change mode ● Signal 18 (SIGTSTP) can be used to suspend a process. ● Signal 19 (SIGCONT) can be used to un-suspend it. ● PID: Process Id **Check Your Understanding** 1. You must first connect to the _ _ _ _ _ _ _ _ _computer in order to enter the UNIX environment. a. UNIX b. Macaintosh c. Windows d. All of the above 2. One-line statements that operate on the specified operands to accomplish some action are referred to as _ _ _ _ _ _ _ _ _ _. a. Arguments b. Commands 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

150 

|**Notes**<br>c.<br>Operators<br>d. Links<br>e|
|---|
|3.<br>Mkdir command used for:<br>a. Deleting directories<br>b. Copying directories<br>c.<br>Moving directories<br>d. Making directories<br>nlin|
|4.<br>_ _ _ _ _ _ _ _ _is a mechanism for changing the input source and/or output<br>destination.<br>a. Command<br>O|
|b. Programme<br>|
|c.<br>Redirection<br>|
|d. none of the above<br>|
|5.<br>Using the _ _ _ _ __ operator, the input source is redirected (to something other than<br>the default, which is the keyboard)<br>rs|
|a. (less than)<br>|
|b. greater than<br>|
|c.<br>equal to<br>|
|d. twice greater than<br>|
|6.<br>The _ _ _ _ _ _ _ _ operators are used to redirect the output destination.<br>|
|a. Less than<br>|
|b. Equal to<br>|
|c.<br>greater than<br>|
|d. None of the above<br>|
|7.<br>The_ _ _ _ __ _ _ _ operator is used to redirect output (from a command) that would<br>normally be sent to a terminal to a file.<br>ty|
|a. redirection<br>|
|b. input redirection<br>|
|c.<br>Standard input<br>|
|d. output redirection<br>|
|8.<br>The _ _ _ _ _command creates links between files using the command line. It allows<br>you to create both hard and symbolic links to data stored on disc.<br>|
|a. chmod<br>|
|b. ln<br>|
|c.<br>umask<br>|
|d. none of the above<br>|
|Amity Directorate of Distance & Online Education<br>|



151 

**Unix Operating System and Shell Programming** 

   9. A _ _ _ _ _ _ link is a direct connection to data on a hard drive. a. Link b. Symlink 

- **Notes** 

- a. Link b. Symlink c. Hard d. all of the above 

- 10. _ _ _ __ _ _ _links can be used to link a folder on an external hard drive across file systems. a. Symbolic b. hard c. both a and b d. None of the above 

- 11. _ _ _ _ _ _ _ _ _includes a versatile technique of safeguarding files. a. linux b. windows c. machintos d. UNIX 

- 12. The_ _ _ _ __ _ command sets the default permissions for newly created files. a. chmod b. umask c. Redirection d. all of the above 

- 13. The person who generated the file is usually the_ _ _ _ _ _. a. naïve user b. administrator c. system user d. none of the above 

- 14. _ _ _ _ _ _ _ _ _is a command for changing file and directory access permissions. a. change mode b. umask c. permissions d. None of the above 

- 15. _ _ _ _ _ _ _ _ _includes a versatile technique of safeguarding files. a. linux b. windows c. machintos 

**Notes** 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

152 

|**Notes**<br>|d. UNIX<br>16. _ _ _ _ _ _ _ _can be used to suspend a process.<br>e|
|---|---|
||a. Signal 18<br>b. Signal 19<br>in|
||c.<br>Signal 20<br>d. Signal 17<br>nl|
||**Exercise**<br>1.<br>How Telnet Connect through Login Account, Password, Logout?<br>O|
||2.<br>Define Internal and External Commands.<br>|
||3.<br>Explain difference between Internal and External Commands.<br>|
||4.<br>Explain current Working Directory.<br>|
||5.<br>Define home Directories.<br>|
||6.<br>How to create new directories?<br>7.<br>How to create Creating Files – touch, cat?<br>8.<br>How to move, deletes and copy files?<br>9.<br>How to view file - cat, more, pg, less?<br>10. What do you mean by getting online help; manual pages?<br>11. Define meta characters, wildcards.<br>12. What are Listing Files, Hidden Files?<br>13. Define Redirection.<br>14. How to redirecting output and error?<br>15. Define the concept of user and group permissions and its dependencies.<br>Univers|
||16. What do you mean by changing permissions?<br>17. What do you mean file links?<br>18. What do you mean by types of links?<br>19. What do you mean by ln Command?<br>20. Define the concept of jobs and process.<br>ity|
|A|21. Define process id foreground and background jobs.<br>22. How to suspend and interrupt a process?<br>23. What do you mean by killing jobs?<br>|
||**Learning Activities**<br>|
||1.<br>Explain various internal and external commands.<br>|
||2.<br>How to create files using touch and cat commands?<br>3.<br>Explain different jobs command.<br>|



1. 2. 3. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

153 

4. Explain the use of following commands head, tail, Cal, banner. **Notes** 

**Check Your Understanding - Answers** 1. a 2. b 3. d 4. c 5. a 6. c 7. d 8. b 9. c 10. a 11. b 12. b 13. c 14. a 15. d 16. a 

**Further Readings and Bibliography:** 1. Unix Power Tools, Tim O’Reilly 2. Mastering Linux Shell Scripting: A Practical Guide to Linux Command-line, Bash Scripting, and Shell Programming, 2nd Edition, Andrew Mallett and Mokhtar Ebrahim 

3. Classic Shell Scripting: Hidden Commands that Unlock the Power of Unix, Arnold Robbins and Nelson H. F. Beebe 

4. The Linux Command Line, 2nd Edition: A Complete Introduction, William Shotts 5. A Practical Guide to Linux Commands, Editors, and Shell Programming, Mark G. Sobell 

6. Learning the bash Shell, Book by Cameron Newham 7. Linux Command Line and Shell Scripting Bible, Christine Bresnahan and Richard BLUM 

8. How Linux Works: What Every Superuser Should Know, by Brian Ward 9. UNIX: The Complete Reference, Second Edition, Rachel Klee, Douglas A. Host, Richard R. Rosinski, Kenneth H. Rosen 

Amity Directorate of Distance & Online Education 



<!-- Start of picture text -->
154<br><!-- End of picture text -->



<!-- Start of picture text -->
Unix Operating System and Shell Programming<br><!-- End of picture text -->

**Module - III: VI Editor Notes Learning Objectives: At the end of this module, you will be able to understand:** ● Command Mode, Insert Mode and Last Line Mode ● Commands to Change Word, Change Line ● Command to Delete Character, Insert Line, Delete Text ● Commands to Delete Current Line, Delete n Lines, Delete Remainder of Lines ● Command for Copying and Moving; Saving and Exiting ● Command for Moving the Cursor; including Other Files ● Introduction to Shell Scripting, Concept of Vi Help ● Running Shell Commands; Search and Replace Commands; Commands for Changing and Deleting Text ● A Sample Code Snippet of a Shell Script **Introduction** Anyone who uses a computer can write programmes in any of the available programming languages. The user would at the very least prepare a text file in the form of a letter, either to send by mail or via e-mail, using the word processing tool. In all of these situations, the users type in the programme or letter that they have prepared. Most of the time, it is not practical to prepare correct programmes or letters and then type them into the computer accurately at the same time. Corrections to those programmes or letters are frequently required by the user. Inserting text, erasing characters or lines, shifting paragraphs, and so on are all examples of corrections. Editing is the term used to describe the process of carrying out such tasks. A special software package called the editor is used to enter programmes or texts into computers and edit them. There are numerous sorts of editors available nowadays. The popular editors vi, vim, and emacs are being used with various types of Unix systems. All of these editors are full-screen. The earliest Unix editor was called ed, and it was a line editor. Ken Thompson was the one who came up with the idea. Every line in the file will be numbered in line editors, and lines for editing will be picked based on these line numbers. The user can only work with one line at a time. Later, at the University of California, Berkeley, Bill Joy developed ex, a more sophisticated line editor (the extended editor). Compared to ed, the ex editor is significantly more complete and powerful. Joy went on to create a screen-oriented interface for ex. The vi editor was named after the ex editor’s screen-oriented interface, where vi stood for visual. Because vi supports all of the ex commands, a huge number of ed commands are still available today. Aside from the ex commands, Vi has its own set of special commands and rules for using the entire screen. 

Amity Directorate of Distance & Online Education 

155 

**Unix Operating System and Shell Programming** 

**Notes** 

Users can see at one screen full of information at a time and edit on the entire screen full of information using the vi editor. This feature gives the user a more accurate view and feel of the file. 

As a result, the vi editor is called a visual editor. Otherwise, unlike modern wordprocessing systems, it does not have a lot of graphic techniques built in. The vim editor is an upgraded version of the vi editor that is included with LINUX. The sections that follow provide a thorough examination of the vi editor’s most important features. 

We can write these commands in a file and execute them in shell to prevent this repetitive labour because shell can take commands from files as input. Shell Scripts or Shell Programs are the names given to these files. The batch file in MS-DOS is analogous to shell scripts. Each shell script has a.sh file extension, such as myscript.sh. Shell scripts have the same syntax as other programming languages. It will be quite simple to get started if you have prior knowledge with any programming language such as Python, C/C++, or others. ● A shell script comprises following elements – ● Shell Keywords – if, else, break etc. ● Shell commands – cd, ls, echo, pwd, touch etc. ● Functions ● Control flow – if..then..else, case and shell loops etc. Why do we need shell scripts? **There are many reasons to write shell scripts –** ● To prevent having to do the same thing over and over again. ● Shell scripting is used by system administrators to do routine backups. ● Monitoring of the system. ● Adding new features to the shell, and so on. **Advantages of shell scripts** ● The command and syntax are identical to those entered directly on the command line, thus the programmer does not need to switch to a new syntax. ● Shell scripts are substantially faster to write. ● Quick start ● Debugging in real time. **Disadvantages of shell scripts** ● Easily prone to costly errors, a single blunder can cause the command to change, potentially causing harm. ● Execution time is slow. ● Design errors in the syntax or implementation of the language. ● Large and intricate tasks are not well suited to this tool. ● Unlike other programming languages, it provides a minimum data structure. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

156 

**3.1 Vi Editor Notes** The vi editor is the default editor that comes with the UNIX operating system (visual editor). We can edit an existing file or create a new one using the vi editor. This editor can also be used to read a text file. Visual editor is abbreviated as vi. It’s a fullscreen editing programme. Because vi is the standard editor in the POSIX standard, it is available on practically all Unix variations. Because of its fullscreen editing features and a variety of other aesthetic options, vi editor became well-known. The vi editor still supports many of the ex (and ed) commands. Under Linux, vi editors are also available in the form of vim (vi enhanced) editors. The vi command is entered at the shell prompt to launch this editor. The vi editor has three modes of operation, which are detailed in the following sections. **3.1.1 Command Mode, Insert Mode and Last Line Mode** The vi text editor has three general editing operation modes: Command Mode, Insert Mode, and Last Line Mode. **Command Mode** This is the mode that the user enters as soon as the vi command is used to enter the vi environment from the shell. All keys pushed by the user are interpreted as editor commands when the user is in command mode. In this mode, the keys pressed are not visible on the screen. As can be observed in the figurebelow, the user can enter either the input mode or the ex mode from the command mode of the vi-editor. Any of the commands listed below can be used to enter the input mode. THE SHELL PROMPT SHELL $vi malnad Z into vi :x, :wq, :q! O, O, r , I I s, S, a A ex insert command mode mode mode <enter> <esc> edit **Figure: Modes of the vi-editor** o, O, r, R, i, I, s, S, a, A (oOrRiIsSaA read as Orissa, an Indian state) o and O stand for opening a line, r and R for replacement, I and I for insertion, s and S for substitution, and a and A for appending in the above instructions list. Using the key, the control can be returned to command mode. Commands input in command mode are not displayed on the screen; instead, they act. Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

157 

The ex prompt, which is the colon character, can be used to enter the ex mode **Notes** from within the command mode (:). When the editor is in ex mode, pressing the key returns it to command mode. **Insert Mode** Input text mode or insert mode are other names for this mode. The user can enter this mode by using any of the following commands, as indicated in the previous subsection: i, I, a, A, o, O, r, R, s, S (orisa) This mode allows for new text to be inserted, old text to be appended to, and text to be replaced. By pressing the Esc key, the user can return to command mode at any moment (liberal use of the Esc key is recommended). When you press the Esc key while in command mode, nothing happens; it just beeps to let you know that you’re already in command mode. 

moment (liberal use of the Esc key is recommended). When you press the Esc key while in command mode, nothing happens; it just beeps to let you know that you’re already in command mode. **Last Line Mode** This mode enables the user to use the commands in the vi screen’s bottom line. In fact, the command line is the bottom line (the last line) on the vi screen. The user can enter ex mode from command mode by inputting the colon character (:). The most significant benefit of this mode is that the commands submitted in it are printed in the command line, which is the last line. The editor is now in ex mode, as indicated by the colon (:) prompt in the last line. Anything typed before the colon (:) prompt is considered an ex command. Using the Enter key, the user can return to command mode. **3.1.2 Commands to Change Word, Change Line** What exactly are the elements of editing? You wish to insert text first (a forgotten word or a new or missing sentence), then erase text (a stray character or an entire paragraph). You must also alter the letters and words (to correct misspellings or to reflect a change of mind about a term). You might want to relocate text from one part of your document to another. You may also need to copy text to reproduce it in another portion of your document. In contrast to many word processors, vi’s command mode is the default. With just a few keystrokes, you can execute complex, interactive modifications. You can use any of the “insert” instructions to insert raw text, and then type away. Basic commands are limited to one or two characters. Consider the following scenario: i Insert cw Change word You can quickly modify a file by using letters as commands. You won’t have to memorise a bank of function keys or stretch your fingers to reach inconvenient key 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

158 

combinations. You’ll never have to take your hands off the keyboard or fiddle with several menu levels again! The letters that conduct the commands may be recalled for the most part. Almost all commands have similar patterns and are interconnected. The c command modifies the text. It works in the same way as the d command, only it puts you in insert mode. If you enter visual mode (v), highlight a word (w), and then press c, the word will vanish and you will be in insert mode. In the scenario below, we’ve changed the boss to an idiot The boss said ... The boss said ... The said .... The idiot said ... The c command in normal mode works similarly to the d command, only it puts you in insert mode. cw for example, modifies a word. Or, to put it another way, it deletes a word before putting you in insert mode. This command is demonstrated in the diagram below. There’s a saying that there’s a simple, straightforward, and incorrect solution to every problem. That is the situation with the cw command example presented above. Except for the cw and dw commands, the cmotion command is identical to the dmotion command. Unlike the cw command, which deletes the text up to the space after the word (before entering insert mode), the dw command deletes the word and the space after it. To err is human, To really foul up you need a computer. a word (w) Change Word: screw To erris human, To reallyscrewup you need a computer.screwup you need a computer. cwscrew <Esc> c – Change. 

# **Notes** 



<!-- Start of picture text -->
a word (w)<br>Change Word: screw<br>To erris human, To reallyscrewup you need a computer.screwup you need a computer.<br>cwscrew <Esc><br>c – Change.<br>w – Word (the motion)<br>screw<blank> (text)<br><Esc> - End insert<br><!-- End of picture text -->

The cc command affects the whole line. In other words, it deletes the line before switching to insert mode. In other words, cc, like dd, works on the current line. Similarly, the commands c$ and C move the cursor to the end of the line. 

#### **Change Line** 

To repeat the effect, either the full sequence or the text object might be preceded by a number. You may for example, set the cursor on line 96 and enter either to alter lines 96 through 99 as seen below. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

159 

:96,99!sort **Notes** Place the cursor anywhere on the line and type cc to replace it. The line vanishes, leaving you with a blank line to write your new text on (which can be of any length).  To exit, press Esc. Highlighting numerous lines of text and pressing the Tab key in most GUI editors, such as gedit, will indent the lines by one tab character. To get the same effect in VIM, first decide how many tab characters you want to add or remove. Shiftwidth must be assigned this number. Next, determine the size of the depression (how many characters of space a tab character should represent). Set tabstop is a command that can be used to accomplish this. The shiftwidth value should be a multiple of the tabstop size if you want an indentation with only tab characters and no space characters. For example, I like my tabs to represent four spaces. So I set the tabstop size to be four: :settabstop=4 I also want the lines of text to be indented with 4 tabs, so I set the shiftwidth size to be 16 (16/4 = 4): setshiftwidth=16 To pick lines of text in VIM, go to the visual mode by pressing the upper-case V character in command mode. The letter V in upper case allows you to pick multiple lines of text. To indent the lines, press the right arrow key > after selecting the lines of text. 4 tab characters will be used to indent these lines. When the cursor is on a line, use the right arrow key twice (») to indent only that line. Indentation is removed by pressing the left arrow key. **3.1.3 Command to Delete Character, Insert Line, Delete Text Characters** You frequently want to erase a single character or two while editing a file. X deletes a single character in the same way as r alters a single character. The x command deletes any character on which the cursor is currently located. You can erase the letter 1 in the next line by pressing x. Today, I'lll start Today, I'lL_start putting x putting delete character The X command removes the character immediately preceding the cursor. To delete a certain number of characters, prefix either of these commands with a number. 5X for example, deletes the five characters immediately to the left of the cursor. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

160 

**Insert Line Notes** There are two modes in the vi editor: command mode and insert mode. In contrast to many word processors, vi’s command mode is the default. To insert lines of text, enter insert mode with a command and then type away. The majority of commands are only one or two characters long. **For example:** i  insert [address] i[!] text Insert text on the line before the supplied address, or on the current line if no address is specified. During text input, add a! to toggle the autoindent setting. Enter a line consisting solely of a period to end new text input. **Delete Text** It’s unusual that the text you enter in your file is perfect. You’re looking for mistakes or wish to improve a phrase. You must be able to alter the text once it has been entered. What exactly are the elements of editing? You’d want to add some text (a forgotten word or a missing sentence). And you wish to get rid of certain text? (a stray character or an entire paragraph). You must also alter the letters and words (correct misspellings or reflect a change of mind). You wish to relocate text from one part of your document to another. You may also need to copy text to reproduce it in another portion of your document. There are four basic edit commands: I for insert, c for change, d for delete, d then p for move (delete and put), and y for yank (copy). This section goes over each sort of edit. We can also use the delete command, d, to remove any text from your file. The delete command, like the modify command, requires an argument (the amount of text to be operated on). You can remove using the dw command, the dd and D commands, or other movement instructions. With all deletions, go to where you want the modification to happen and type delete (d) followed by the amount of text you want to get rid of (such as a text object, w for word). **Words** Assume you wish to remove one use of the word srurt from the first line of the following text. Today, I'll start Today, I'll_ start putting together dw start putting together a written plan delete worda written plan thatth shows different thatth shows different 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

161 

The dw command deletes a word from the cursor’s current location to the end. As a **Notes** result, dw can be used to erase a word’s component. thatth shows different thatshows different dw delete word As you can see, dw not only erased the rest of the word, but also the space before any consecutive words on the same line. De, which deletes only to the end of the word, might be used to keep the space between words. thatth shows different that_shows different de delete to word end You can also remove a line backwards (db) or at the end or beginning (dS or do). **3.1.4 Commands to Delete Current Line, Delete n Lines, Delete Remainder of Lines** The dd command deletes the whole line on which the cursor is now positioned. You can delete the first two lines using the same text as in the previous example, with the cursor positioned on the first line as shown: Today, I'll_ written plan start putting together 2dd that shows different a written plan delete first that shows different 2 lines Line deletions seem differently if you’re using a dumb terminal or one that runs at less than 1200 baud. Until you scroll past the bottom of the screen, the stupid or slow terminal will not redraw the screen. Instead, the deletion is written as: @ @ a written plan that shows different Until the terminal redraws the full screen, a @ sign “holds the place” of the deleted line. (Depending on the terminal you’re using, you can force vi to redraw the screen instantly by hitting CTRL-L or CTRL-R.) From the cursor location to the end of the line, the D command deletes: 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

162 

**Notes** Today, I'll start Today, I'll start putting together a D putting together a written plan delete to written plan that that shows different end of line that_ **Delete n Lines** If tapping keys on the keyboard is troublesome for you, you can erase numerous lines at once by adjusting the aforementioned command. You can specify the number of lines you want to remove instead of simply pressing dd. For example, typing 3dd will delete the next three lines from the file. You must first switch to command mode in order to delete lines inside a defined range (press Escape while in normal mode). Then, to make your own deletion command, use the following syntax: :[start],[end]d To eliminate the lines between ranges one and five for example: :1,5d In the aforementioned command, you can also utilise wildcard characters. . (Dot): Refers to the current line $ (Dollar): Denotes the end of file % (Percentage): Matches all the lines in the file :.,5d #deletes lines between the current line and the fifth line. :.,$d #removes all lines starting from the current line till the end. :%d #clears the entire file Delete Remainder of Lines D: -Start from the current cursor point and delete the rest of the line. The vi delete to pattern command removes everything up to the word while from the cursor, but leaves the rest of both lines intact. **3.1.5 Command for Copying and Moving; Saving and Exiting** A letter, a word, a line, a group of lines, or an entire file is considered text for the sake of explaining and understanding the copying and transferring processes. Copying entails extracting the relevant text and then inserting it into the file at any desired location. Moving entails erasing the required text and then inserting it into the file at any desired location. Using vi, the removing and placing activities are referred to as yanking and putting, respectively. The text that is pulled or removed is saved in a buffer for general use. When the put command is used, the contents of this buffer are automatically inserted. 

Amity Directorate of Distance & Online Education 

163 

**Unix Operating System and Shell Programming** 

**Notes** 

#### **More Editor Buffers** 

The editor buffer is a duplicate of the file that vi works on. This buffer is the only one that is affected by any editing activity. The user must write or save the modifications made to the original file for the change to take effect. Any of the save commands can be used to save the contents of the editor buffer into the actual file. There are up to 36 buffers available in vi. They really are. 

- Unnamed buffer 

- Named buffers: “a, “b, “c, …, “z 

- Numbered buffers: “1, “2, “3, …, “9 

The general-purpose buffer is another name for the nameless buffer. When a text is modified or erased, the old text is not immediately discarded. Instead, vi copies the previous material to an unnamed buffer and holds it there until the current vi session is finished or some other text manipulation is done. This has the advantage of assisting with text recovery (by, using the undo command u). 

is modified or erased, the old text is not immediately discarded. Instead, vi copies the previous material to an unnamed buffer and holds it there until the current vi session is finished or some other text manipulation is done. This has the advantage of assisting with text recovery (by, using the undo command u). The named and numbered buffers can be used to move text blocks around a file or between files. It is required to use double quotations (“) at the start of the named and numbered buffer names. **Deleting the Text** Character deletion commands are represented by the characters x and X. The X command deletes one character to the left of the current cursor position. Using the x command, a character under the current cursor location is eliminated. Both the x and X can be utilised with repetition factors. When the 3x command is used for example, three characters to the right of the current cursor position are erased, and when the 3X command is supplied, three characters to the left of the current cursor location are deleted. The dd command can be used to delete a line under the current cursor location. This command can also be used with repeat factors. The 4dd command for example, eliminates four lines starting from the current line. The d command in ex mode can also be used to delete one or more lines. For instance,:d deletes the current line,:$d deletes the previous line,:1,4d deletes lines 1 through 4, inclusive, and so on. The editor remains in command mode after all delete actions have been completed. **Yanking the Text** Yanking is the process of extracting a copy of the required text in vi. The grabbed text is saved in the general-purpose buffer by default. The grabbed text can alternatively be saved in a named or numbered buffer. The yank command is used in a variety of ways, as shown in the table below, along with a brief explanation. The existence of a y or Y in the command implies a yank command, as seen in the table. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

164 

**Notes** Command Purpose yh Yank a character to the left of the current cursor position. 3yh Yank three characters to the left of the current cursor position. Yank from the current character to next word. yw yy or Y Yank the current line. y2k Yank current line and two lines above the current line. 3Y Yank three lines including the current line. y$ Yank till the end of the current line. y) Yank from the current character to next sentence. y} Yank from the current character till the end of the paragraph. 3y Yank three characters. **Placing the Text** The operation of putting (also known as pasting in word processing) is called putting in vi. The p (lowercase p) or P (uppercase P) commands are used to put something together. The p (lowercase) command moves the cursor just after or below the current contents of the general-purpose buffer. The P (uppercase) command displays the contents of the generalpurpose buffer immediately before or above the cursor. The size of the text being handled determines the placement position, such as to the left or right of the current cursor position, or above or below the current line. If the text being handled is a single character or a single word, it will be placed before or after the cursor location. If the text to be handled is a single line or a series of lines, the cursor will be placed above or below the current cursor location. The yanked or erased contents of the general-purpose buffer could be the current contents. **The m Command—Placing a Marker** The m command inserts an electronic marker into a text at any point. It can be referred to or returned to at any time. Markers are commonly used to indicate where text should be moved, written, copied, or erased. In a file, more than one marker can be used. Lowercase is used for marking. The user cannot see this letter or the marking. The vi, on the other hand, can see it. These identifiers are only valid for the current session. To put it another way, once a file is closed, any markings on it will be erased. Any place in a file can be marked by moving the cursor there and then issuing the m command, where a act is the marker. ma The line on which the cursor is placed will be marked with the label a when the aforementioned command is issued. The command ‘a’ can be used to return to this highlighted line (i.e., a single quote mark followed by the marker label). Following the aforementioned instructions, a few lines of text from the marked line to the line on which the cursor is presently situated can be erased using the delete command d, as well as the mark label with the command d’a. Similarly, the commands 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

165 

y’a and so on can be used to yank required lines of text. **Notes** Two markers are used to delete, move, or copy larger blocks of text. One of these markers is placed at the beginning of the block, while the other is placed at the end. If an is the block begin marker and b is the block end marker, then using the ex modecommand:’a,’b d, the block between the markers a and b is erased. All lines between the markers a and b, as well as the lines on which these markers are present, will be erased when this command is run. It’s worth remembering that line numbers can also be used to delete or yank larger pieces of text. Other related tasks, such as yanking, moving, and copying, can be done in the same way. **Saving and Exiting** The vi editor allows us to exit it with or without saving the material. It also allows us to continue entering or altering content while writing to the file. To save the file, save and leave the vi editor; to exit without saving or to do equivalent activities, use the keys listed in the table below: **Table: Commands to save the file and quit the vi editor** Command Action :w Writes or saves the content to the file and continues editing, i.e., it does not quit vi :9 Quits vi if the file is not modified :x Saves and quits file :wq Writes to the file and also quits vi ZZ Writes to the file and also quits vi :q! Quits vi without saving changes Note: When we type the colon commonds, the colon and the command appear in  the lower left corner of our screen. On pressing the Enter key, the command is executed. **Example** Take for example, the file a.txt in the vi editor, which contains the following information. This is MCE Microchip Computer Education Ajmer. We are working on vi editor. It appears to be very interesting. ~ ~ ~ ~ ~ “a.txt” [New file] 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

166 

If we press Esc followed by:wq while in insert mode, the contents of the file will be **Notes** saved, and we can continue with our editing activity. If the file is the same as the last saved version and has not been edited, pressing:q will exit the vi editor. The contents of the file will be saved and we can exit the vi editor by pressing:x,:wq, or ZZ. We use the command:q! to exit the vi editor without storing the content. **3.1.6 Command for Moving the Cursor; including Other Files** To edit, the cursor must first be moved to the correct position, and then the editing must be completed. There are numerous commands that may be used to move the cursor. Moving by one position in all directions, moving by one word in either of the horizontal directions, moving to either ends of a line, moving to either ends of the screen or the file, and so on are all examples of different forms of cursor motions. All of these movement commands are given in the editor’s command mode. **Moving by One Position** Changing the cursor one position indicates moving one character position to the left or right, or one line above or below the current line. The commands used for this purpose are listed below. **Command Purpose** H or Backspace Moves the cursor by one character persition to the left. I or Spacebar Moves the cursor by one character position to the right. J (lowercase) moves the cursor down one line forom its present position in the same column. k (lowercase) Moves the cursor up one line from its present position in the same column. + or Enter Moves the cursor down one line to its beginning. – Moves the cursor up one line to its beginning. The four arrow keys on the right side of current keyboards can also be used to do the above-mentioned cursor movements. However, using the arrow keys for these movements is not suggested. **Moving by Words** The web instructions listed below can be used to move the pointer across words. The behaviour of these instructions is determined by the cursor’s current position. **Command Purpose** w (word) Moves the cursor forward to the first character of the next word or the next punctuation mark. e (end) Moves the cursor forward to the last charactger of the current word or the next word or the next punctuation mark. b (back word) Moves the cursor backward to the first character of the current word or previous word or the previous pu nctuation mark. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

167 

When the file being edited has a high number of punctuation marks, using these **Notes** commands becomes tedious. Uppercase WEB commands are utilised in these situations. The capital WEB instructions are identical to the lowercase WEB commands, with the exception that punctuation marks are ignored. **The Repeat Factor** Using a factor called the repetition factor, almost all vi commands can be executed multiple times. A repetition factor is just an integer that is added to the beginning of a command. For example, the repetition factor in the 3w command is 3, the repetition factor in the 5J instruction is 5, and so on. The cursor advances forward three words when the command 3w is used, and the following five lines are joined to the current line when the command 5J is used. It should be noticed that the repetition factor and the command should not be separated by any blanks. **Moving to Either Ends of a Line** The $ (dollar) command advances the cursor to the end of the current line. The command 0 (zero) moves the cursor to the start of the line. The (caret) command places the cursor at the start of the current line on the first non-blank character. In the event of indented lines, this command comes in handy. A list of these commands is provided below. **Command Purpose** $ (doller) Moves the cursor to the end of the current line. 0 (zero) Moves the cursor to the beginning of the current line. ˄ (caret) Moves the cursor to the first non-blank character at the beginning of the current line. **Moving to the Top, Bottom or Middle of the Screen** Using the H, L, and M commands, the pointer can be moved to the top of the screen, that is, the first line on the current display screen, the bottom of the current display screen, that is, the final line on the screen, and the middle line of the current display screen, respectively. A list of these commands is provided below. **Command Purpose** H (High) Moves the cursor to the beginning of the top line on the current screen. L (Low) Moves the cursor to the beginning of the last line on the current screen. M (Mid) Moves the cursor to the beginning of the middle line on the current screen. Consider the following line of text, which is the last line on the current vi screen, and the cursor is currently positioned someplace above it. L$2b is the smallest set of vi commands that places the cursor on the C character of the COMMAND. 2b moves the cursor backwards by two words to the beginning of the word, L moves the cursor to the beginning of the last line on the screen, $ moves the cursor to the end of this line, and L moves the cursor to the beginning of the word. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

168 

When the following sequence of commands are supplied one after the other, the **Notes** cursor will shift to the lone comma character location on this line. 6b, 6W, $, 10b, 4e **Moving by Screens** The and instructions can be used to move (scroll) a single screen full of information. Using and commands, a half-screen full of information can be moved (scrolled). It should be noticed that f denotes forward movement, b denotes backward movement, u denotes upward movement, and d denotes downward movement. The behaviour of these instructions is summarised below. All of these commands can also be used with repeat factors. **Command Purpose** Ctrl-f (forward) Scrolls up the screen by one screen. Ctrl-b (backward) Scrolls down the screen by one screen Ctrl-u (up) Scrolls up the screen by half screen. Ctrl-d (down) Scrolls down the screen by half screen. The command is a helpful command that belongs to this category of commands. This command causes the entire screen to be repainted. When the display screen becomes jumbled, this command comes in handy. This command does not allow for the usage of repetition factors. **The G (go) Command** If every line is numbered, the cursor can move faster throughout the full editor buffer. The command mode :set number or :set nu commands can be used to number every line in the file. The user can then use the line number and the go command G to move the cursor to any desired line. The G command is also supplied in the editor’s command mode, as is customary. The following are some examples. **Command Purpose** 20G Moves the cursor to the beginning of the line number 20. 1G Moves the cursor to the beginning of the very first line. G Moves the cursor to the beginning of the last line. The command can be used to find the line number of a current line. The name of the file being edited, the current line number, the number of lines in the file, and the percentage of the file (in lines) that precedes the cursor in the last line are all displayed when this command is used. **3.2 Shell Scripting** You interact with shell indirectly if you use any major operating system. When you use terminal on Ubuntu, Linux Mint, or any other Linux distribution, you are communicating with shell. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

169 

**Notes** 

Shells are usually interactive, which means they accept user commands as input and execute them. However, there are times when we need to run a series of instructions on a regular basis, and we must type all commands into the terminal each time. 

### **3.2.1 Introduction to Shell Scripting, Concept of Vi Help** 

The shell is a programme that gives the user a command-line interface to use the operating system’s functionality. A shell script is a computer programme that performs specified functions. Shell scripts are usually used to avoid doing the same thing over and over again. Instead of entering in commands one after the other n times, you can construct a script to automate a series of instructions to be run one after the other. 

to automate a series of instructions to be run one after the other. A text file containing one or more commands is known as a shell script. After all of this, it may appear that this is a simple task, but that is exactly what a script is. The power of shell scripts, on the other hand, is not in the concept’s simplicity, but in what you can accomplish with them. Shells are usually interactive, which means they accept user commands as input and execute them. However, there are times when we need to run a series of instructions on a regular basis, and we must type all commands into the terminal each time. **The First Shell Script** Each of these commands completes a simple task flawlessly and quickly. Using just one command to complete a task is frequently discovered to be insufficient. To put it another way, completing a task necessitates the use of many commands. In such cases, all of the relevant commands are placed in a separate file, which is then performed in the proper order. A shell programme or shell script is a collection of commands that are combined into a single unit within a file and run sequentially. A shell script may also include commands for selective execution (control commands), I/O operations (such as read and echo commands), commands for repeated execution (loop–control structures) of a collection of commands or statements, shell variables, and other features. A shell script has the same name as any other file. A shell script’s name, on the other hand, is always preceded by the.sh extension. A shell programme runs in interpretive mode, which means that one sentence at a time is executed. As a result, shell programmes take longer to execute. As a result, shell scripts are typically developed at a later stage in the development of an application package. They’re converted to a higher-level language code after they’ve been tested (like C). An example of a shell script is given below, which may be found in the file my script.sh. $cat my_script.sh clear 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

170 



<!-- Start of picture text -->
Amity Directorate of Distance & Online Education<br><!-- End of picture text -->

echo “This is my first shell script.” **Notes** echo “Today’s date is `date | cut –d “ “ –f 1–3`” echo “Now the time is `date | cut –d “ “–f 4`” echo “GOOD LUCK” $ When a script file is created, it will only have read and write permissions. In other words, a shell script will not have the execute permission assigned to it when it is written. **Concept of Vi Help** VI can be classified into three states: command mode, insert mode, and last line mode. ● Command mode It allows you to move the screen pointer, delete characters, words, or lines, move and copy a portion, and go into insert mode or last line mode. vi is in Command Mode when it first starts up. vi considers any characters we input as commands in this mode, and hence does not display them in the window. We can use this mode to go through a file and delete, copy, or paste text. ● Insert mode Only in insert mode can you type text. To return to command line mode, press ESC. This mode allows you to add text to the document. In this mode, everything you type is interpreted as input and then saved to a file. The vi opens in command mode by default. You must be in insert mode to enter text. Simply type i to enter insert mode. Insert mode can be exited by using the Esc key, which will return you to command mode. ● Last line mode Set the editing environment, such as the searching string, listing line number, and so on, before saving the file or exiting VI. While vi is in Command Mode, type a colon [:] to enter Line Mode. Vi will wait for a command while the pointer jumps to the last line of the screen. You can use this mode to conduct operations like storing files and running commands. However, we simplify VI into two modes in general, namely, the last line mode and the command line mode (command mode). **3.2.2 Running Shell Commands; Search and Replace Commands; Commands for Changing and Deleting Text** Unix doesn’t seem to mind if you’re using one of the system’s built-in commands. To execute a command, type: 

171 

**Unix Operating System and Shell Programming** 

**Notes** 

|ls<br>|
|---|



|Type the command at the shell prompt and hit Enter.<br>|
|---|
|To run a specific command:<br>|



|/home/jdoe/scripts/ls<br>|
|---|



It’s likely that you’ll want to develop a script that lists the files in your directory in a unique fashion, such as a script that lists the files and saves the listing to a new file for later reference. (You could call it something else, but you could absolutely call it ls.) Enter the entire path of the script to run it (so Unix doesn’t just run the first one it finds in your path). 

The :! command allows you to enter the name of a shell command, which is 

The :! command allows you to enter the name of a shell command, which is executed within vi. For example, the command :!ls -F executes the ls command and displays the results on your screen. The :r! command is similar to :!, but includes the standard output of the command in the buffer. The command: :r!ls -F As you’ve seen earlier in this book, you can mix instructions on the same line. Simply separate the commands with a ; and you’re done. To list files and display the current directory for example, type ls; pwd. When you use a && to join two commands, the system will run them both in order, but only if the first succeeds. You could for example, use mv todolist. To move your todo list to a different file and create a new one, type done && touch todolist. The second command will not run if the first command fails (for example, because you don’t have permission to create a new file). **Search and Replace Commands** There are many more features in vi than are listed here, and the majority of them are accomplished by combining the simple ones we’ve seen. Here are a couple of other interesting nuggets for vi users. The command :[x,y]s/pattern/replacement/flags In the buffer, it looks for pattern between lines x and y and replaces instances of pattern with the replacementtext. replacement is literal text but can contain several special characters to refer to elements in the original pattern. pattern is a regular expression; replacement is literal text but can contain multiple special characters to refer to elements in the original pattern. On lines 1 through 10, inclusive, the following command changes the first occurrence of weeble with wobble: :1,10s/weeble/wobble Instead of specifying line numbers, the percent sign can be used to refer to the full file. In place of x and y, other special symbols might be used. The last line of the file is denoted by $. To refer to the current line, leave x or y blank. 

Amity Directorate of Distance & Online Education 

172 

|**Unix Operating System and Shell Programming**|
|---|



|The flags g and c can be used to replace all instances of pattern on each line,<br>respectively, and to ask for confirmation for each replacement. Unless you just want to<br>replace the first occurrence of pattern on each line, you should use the g flag in most<br>cases.<br>You can also refer to lines with marks. Marks are just one-letter names assigned<br>to cursor points in a document. By dragging the cursor to a spot in the file and entering<br>ma, the mark a will be set at that location. (Marks can be named after any letter from a<br>to z or A to Z.) With the command ‘a, you can move the cursor right to the mark a. (with<br>a backquote). The cursor will be moved to the beginning of the line that the mark an is<br>on if you use a conventional single quotation (as in ‘a’).<br>Marks let you to “remember” cursor points that represent a text region. If you want<br>to search and replace a block of text for example, you can move the cursor to the<br>beginning of the text, make a mark, then move the pointer to the conclusion of the text<br>and type:<br>:’a,.s/weeble/wobble/<br>where ‘a refers to the line containing mark a, and . refers to the current line.<br>Commands for Changing and Deleting Text<br>Using the d or dd commands to erase text and then replacing it with the P<br>command, as mentioned previously, is one technique to copy and move text. For<br>example, if you wish to erase 10 lines, starting with the line containing your cursor, then<br>paste them somewhere else, simply type 10dd (to delete 10 lines), move the cursor to<br>the new text location, and press p. You can also copy text by entering 10dd followed<br>by P (at the same cursor point). This deletes the text and replaces it immediately. By<br>moving the cursor and pressing p many times, you can paste the text somewhere else.<br>The yy command is similar to dd in that it “yanks” text without deleting it. As with<br>dd, you use p to paste the grabbed text. However, keep in mind that each yank action<br>will erase the text that was previously snatched from the clipboard.<br>Rather than lines, the deletion and yank commands can be used on more generic<br>regions. Remember that the d command deletes text by moving the cursor to the end<br>of the line; for example, d$ deletes text from the cursor to the end of the line. y$, on the<br>other hand, drags text from the cursor to the end of the line.<br>Assume you want to yank (or delete) a text section. This can also be done with<br> <br>ity University Online|
|---|



# **Notes** 

Assume you want to yank (or delete) a text section. This can also be done with marks. Set a mark, such as ma, at the beginning of the text that will be yanked. Using the command y’a, move the cursor to the end of the text to be yanked. This moves the text from the cursor to the mark a. (Keep in mind that the ‘a command moves the pointer to the mark a.) When you use d instead of y, the text from the cursor to the mark is deleted. 

Using registers is the most convenient approach to cut, copy, and paste text within vi. A register is just a designated temporary storage area for text that you want to copy between locations, cut and paste within the page, and so on. 

Single-letter names are assigned to registers, and any character from a to z (or A to Z) is acceptable. The “ command (a quotation mark) defines a register, which is then followed by the register’s name, as in “a for register a. Lowercase letters relate to the 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

173 

same registers as their uppercase counterparts: using the lowercase letter overwrites **Notes** the previous contents of the register, whereas using the uppercase letter appends to it. Similarly, “ay’a” yanks text off the cursor and places it in register a. There is no link between the names of the mark and the names of the registers! You can copy text between files by using registers. Simply copy the text to a register, edit a new file with the:e command, then paste the text from the register. **3.2.3 A Sample Code Snippet of a Shell Script** We define a function count lines in this version that counts the number of lines in the file passed as an argument. The value of the argument is accessed by accessing the variable Rs1 within the function. Code 1: #!/bin/bash Counting the number of lines in a list of files # function version count_lines () { local f=$1 # this is the return value, i.e. non local l=`wc -l $f | sed ‘s/^\([0-9]*\).*$/\1/’` } if [ $# -lt1 ] then echo “Usage: $0 file ...” exit 1 fi echo “$0 counts the lines of code” l=0 n=0 s=0 while [ “$*” != “”  ] do count_lines $1 echo “$1: $l” n=$[ $n + 1 ] 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

174 

# **Notes** 

# find the number of directories to move up to # reach at target directory pos=$[$pos+1] if [ “$1” = “$dir” ];then # length of the path_arr dir_in_path=${#path_arr[@]} #current working directory cwd=$PWD 

Amity Directorate of Distance & Online Education 

s=$[ $s + $l ] shift done echo “$n files in total, with $s lines in total” Code 2: # !/bin/bash # A simple bash script to move up to desired directory level directly function jump() { # original value of Internal Field Separator OLDIFS=$IFS # setting field separator to “/” IFS=/ # converting working path into array of directories in path # eg. /my/path/is/like/this # into [, my, path, is, like, this] path_arr=($PWD) # setting IFS to original value IFS=$OLDIFS local pos=-1 # ${path_arr[@]} gives all the values in path_arr for dir in “${path_arr[@]}” do # find the number of directories to move up to # reach at target directory 

##### **Unix Operating System and Shell Programming** 



<!-- Start of picture text -->
175<br><!-- End of picture text -->

limit=$[$dir_in_path-$pos-1] **Notes** for ((i=0; i<limit; i++)) do cwd=$cwd/.. done cd $cwd break fi done } We can’t run our shell script right now because it doesn’t have permissions. We must make it executable by entering the command – $ chmod -x path/to/our/file/jump.sh **Summary** ● The visual editor is vi. Full-screen editing software. Because vi is the POSIX standard editor, it is available on almost every Unix variant. Vi editor gained popularity for its full-screen editing and aesthetic possibilities. Many ex (and ed) commands still work in vi. Vim (vi improved) editors are available under Linux. To use this editor, type vi at the shell prompt. ● A letter, a word, a line, a group of lines, or an entire file is considered text for the sake of explaining and understanding the copying and transferring processes. Copying entails extracting the relevant text and then inserting it into the file at any desired location. Moving entails erasing the required text and then inserting it into the file at any desired location. ● The editor buffer is a duplicate of the file that vi works on. This buffer is the only one that is affected by any editing activity. The user must write or save the modifications made to the original file for the change to take effect. Any of the save commands can be used to save the contents of the editor buffer into the actual file. There are up to 36 buffers available in vi. ● Character deletion commands are represented by the characters x and X. The X command deletes one character to the left of the current cursor position. Using the x command, a character under the current cursor location is eliminated. Both the x and X can be utilised with repetition factors. ● If every line is numbered, the cursor can move faster throughout the full editor buffer. The command mode :set number or :set nu commands can be used to number every line in the file. The user can then use the line number and the go command G to move the cursor to any desired line. The G command is also supplied in the editor’s command mode, as is customary. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

176 



<!-- Start of picture text -->
Amity Directorate of Distance & Online Education<br><!-- End of picture text -->

● The G (go) Command: If every line is numbered, the cursor can move faster **Notes** throughout the full editor buffer. The command mode :set number or :set nu commands can be used to number every line in the file. The user can then use the line number and the go command G to move the cursor to any desired line. The G command is also supplied in the editor’s command mode, as is customary. ● Shell scripts are usually used to avoid doing the same thing over and over again. Instead of entering in commands one after the other n times, you can construct a script to automate a series of instructions to be run one after the other. A text file containing one or more commands is known as a shell script. After all of this, it may appear that this is a simple task, but that is exactly what a script is. The power of shell scripts, on the other hand, is not in the concept’s simplicity, but in what you can accomplish with them. ● A shell script may also include commands for selective execution (control commands), I/O operations (such as read and echo commands), commands for repeated execution (loop–control structures) of a collection of commands or statements, shell variables, and other features. ● VI can be classified into three states: command mode, insert mode, and last line mode. ● Command mode: It allows you to move the screen pointer, delete characters, words, or lines, move and copy a portion, and go into insert mode or last line mode. ● Insert mode: Only in insert mode can you type text. To return to command line mode, press ESC. ● Last line mode: Set the editing environment, such as the searching string, listing line number, and so on, before saving the file or exiting VI. ● If you wish to erase 10 lines, starting with the line containing your cursor, then paste them somewhere else, simply type 10dd (to delete 10 lines), move the cursor to the new text location, and press p. You can also copy text by entering 10dd followed by P (at the same cursor point). **Glossary** ● POSIX: Portable Operating System Interface ● PID: Process Id ● Command Mode: This is the mode that the user enters as soon as the vi command is used to enter the vi environment from the shell. ● Insert Mode: Input text mode or insert mode are other names for this mode. ● Last Line Mode: This mode enables the user to use the commands in the vi screen’s bottom line. ● GUI:Graphical User Interface ● Placing the Text: The operation of putting (also known as pasting in word processing) is called putting in vi. The p (lowercase p) or P (uppercase P) commands are used to put something together. The p (lowercase) command 

177 

- **Unix Operating System and Shell Programming** 

moves the cursor just after or below the current contents of the general-purpose buffer. **Notes** ● H (High): Moves the cursor to the beginning of the top line on the current screen. ● L (Low): Moves the cursor to the beginning of the last line on the current screen. ● M (Mid): Moves the cursor to the beginning of the middle line on the current screen. ● Ctrl-f (forward): Scrolls up the screen by one screen. ● Ctrl-b (backward): Scrolls down the screen by one screen ● Ctrl-u (up): Scrolls up the screen by half screen. ● Ctrl-d (down): Scrolls down the screen by half screen. **Check Your Understanding** 1. _ _ _ _ _ _ _ _ is the process of extracting a copy of the required text in vi. a.  Ranking b.  Yanking c.  Tanking d.  None of the above 2. Vi operates in two distinct ways, called _ _ _ _ _ _ _ _ _ and _ _ _ _ _ _ _ _ _ _ _ _. a.  Input mode and Command Mode b.  Input Mode and Running Mode c.  Output Mode and Command Mode d.  Output Mode and Running Mode 3. Command for moves the cursor forward to the first character of the next word or the next punctuation mark is: a. w b. a c. m d. x 4. The _ _ _ _ command deletes the whole line on which the cursor is now positioned. a. dd b. de c. dt d. none of the above 5. There are four basic edit commands: a. I,c,d,a 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

178 

|**Notes**<br>b. I,c,a,b<br>c.<br>a,n,o,m<br>e|
|---|
|d. I,c,d,y<br>|
|6.<br>The _ _ _ _ _ _ command removes the character immediately preceding the cursor.<br>|
|a. Y<br>|
|b. D<br>|
|c.<br>M<br>|
|d. X<br>|
|7.<br>A shell programme runs in _ _ _ _ _ _ _mode<br>|
|a. Running<br>|
|b. interpretive<br>|
|c.<br>both a and b<br>|
|d. None of the above<br>|
|8.<br>The last line of the file is denoted by _ _ _ _.<br>|
|a. #<br>r|
|b. @<br>|
|c.<br>$|
|d. %<br>|
|9.<br>Which command is used to delete all files in a directory?<br>|
|a. del *<br>|
|b. rm *<br>|
|c.<br>mv *<br>|
|d. rmdir *<br>|
|10. What is the function of cp command in Unix?<br>|
|a. delete a given file<br>|
|b. change the directory<br>|
|c.<br>list all the available files in the current directory<br>|
|d. cp is a command used for copying files and directories<br>|
|**Exercise**<br>|
|1.<br>Explain the command mode, insert mode and last line mode.<br>|
|2.<br>Explain commands to change word, change line.<br>|
|3.<br>Explain command to delete character, insert line, delete text.<br>|
|4.<br>Define commands to delete current line, delete n lines, delete remainder of lines.<br>|
|5.<br>Explain command for copying and moving; saving and exiting.<br>|
|Amity Directorate of Distance & Online Education<br>|



179 

**Unix Operating System and Shell Programming** 

6. Define command for moving the cursor; including other files. 

7. Define Shell Scripting. 

8. Explain the concept of concept of Vi help. 

9. Define Running Shell Commands; Search and Replace Commands. 10. Define commands for changing and deleting text in shell commands. 

#### **Learning Activities** 

1. Write a code to delete 20 lines in a single go. 

2. How to delete a character in vi editor? 

# **Notes** 

**Check Your Understanding - Answers** 1 b 2 a 3 a 4 a 5 d 6 d 7 d 8 c 9 b 10 d **Further Readings and Bibliography:** 1. Vi Editor Pocket Reference, by Arnold Robbins 2. Learning the vi and Vim Editors, by Arnold Robbins and Linda Lamb 3. Vi IMproved, Vim, by Steve Oualline 4. Linux Command Line and Shell Scripting Bible, by Christine Bresnahan and Richard BLUM 5. Classic Shell Scripting: Hidden Commands that Unlock the Power of Unix, by Arnold Robbins and Nelson H. F. Beebe 6. Unix Power Tools, Tim O’Reilly 7. Mastering Linux Shell Scripting: A Practical Guide to Linux Command-line, Bash Scripting, and Shell Programming, 2nd Edition, Andrew Mallett and Mokhtar Ebrahim 8. Classic Shell Scripting: Hidden Commands that Unlock the Power of Unix, Arnold Robbins and Nelson H. F. Beebe 9. The Linux Command Line, 2nd Edition: A Complete Introduction, William Shotts 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

180 **Unix Operating System and Shell Programming** 10. A Practical Guide to Linux Commands, Editors, and Shell Programming, Mark **Notes** G. Sobell 11. Learning the bash Shell, Book by Cameron Newham 12. Linux Command Line and Shell Scripting Bible, Christine Bresnahan and Richard BLUM 13. How Linux Works: What Every Superuser Should Know, by Brian Ward 14. UNIX: The Complete Reference, Second Edition, Rachel Klee, Douglas A. Host, Richard R. Rosinski, Kenneth H. Rosen 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

181 

**Module - IV: Shell Programming Notes Learning Objectives: At the end of this module, you will be able to understand:** ● Shell as an Interpreter, Keywords ● Shell Variables, Environment Variables and Keywords ● Shell Script and Execution Methods ● Redirection, Pipes ● Pattern Matching, Command Substitution ● Setting Positional Parameters (Set Command), Shift ● Assignment Statements, Arithmetic, Logical and Relational Operators, Read, Echo ● Shift, Meta characters ● Test Command: Numerical Test, File Test and String Test ● for Loop ● while and until Loop ● case and switch **Introduction** A shell can be accessed on a Mac or Linux machine via an application named “Terminal,” which is already installed. The Terminal is a command window where we’ll type commands. To access the shell on Windows, you’ll need to download a separate software. There are numerous reasons to study the shell: ● A command line interface is required to use many bioinformatics programmes. Many more include features and parameter options that aren’t visible in the graphical user interface. A good example is BLAST. Many of the advanced features are only available to people who are familiar with shells. ● Your task will be less monotonous with the shell. In bioinformatics, tasks with a huge number of files are frequently repeated. You can automate those tedious activities with the shell, freeing up your time to accomplish more fascinating things. ● Your work will be less prone to errors thanks to the shell. When people repeat the same action a hundred times (or even 10 times), they are more likely to make a mistake. Your computer can repeat the process a thousand times without making any mistakes. ● The shell improves the consistency of your work. When you work with the command line (rather than a GUI), your computer retains track of every step you take, which you may refer to if you need to redo something. It also allows you to clearly convey what you’ve done so that others can examine or apply your method to new data. 

Amity Directorate of Distance & Online Education 

182 

# **Notes** 

|**Unix Operating System and Shell Programming**<br>|
|---|
|●<br>Many bioinformatics tasks need a lot of processing power and can’t be done<br>on your own computer. Remote computers or cloud computing, which can<br>only be accessed through a shell, are ideal for these jobs.<br>|
|**Shell**: A Command-Line Interpreter (CLI) that connects a user to an operating<br>system and allows them to run commands or write text scripts.<br>in|
|**Process**: A process is any task that a user does within the system. A process is a<br>|
|bit more complicated than a task.<br>|
|**File**: A file is a piece of data that lives on a hard disc (hdd) and belongs to a user.<br>|
|**X-windows aka windows**: X-windows, often known as windows, is a Linux mode<br>|
|in which the screen (monitor) can be divided into little “pieces” called windows, allowing<br>a user to perform multiple tasks at once, go from one job to another conveniently, and<br>see graphics in a pleasing manner.<br>|



The C and Tcl shells feature syntax that is quite close to that of the aforementioned programming languages, while the Korn shells and Bash are extensions of the Bourne shell, which is based on the ALGOL language with components from a number of other languages thrown in for good measure. The Perl programming language, on the other hand, was influenced by numerous shells and tools such as awk, sed, grep, and BASIC, Lisp, C, and so on. 

Almquist shell (ash), PowerShell (msh), Z shell (zsh, a particularly common upgraded KornShell), and the Tenex C Shell are some of the other shells accessible on a machine or for download and/or purchase (tcsh). Shells based on Python, Ruby, C, Java, Perl, Pascal, Rexx, and other languages are also widely accessible in various formats. Old shell (osh) is another popular shell, according to its manual page, it’s “an 

● Many bioinformatics tasks need a lot of processing power and can’t be done on your own computer. Remote computers or cloud computing, which can only be accessed through a shell, are ideal for these jobs. **Shell** : A Command-Line Interpreter (CLI) that connects a user to an operating system and allows them to run commands or write text scripts. **Process** : A process is any task that a user does within the system. A process is a bit more complicated than a task. **File** : A file is a piece of data that lives on a hard disc (hdd) and belongs to a user. **X-windows aka windows** : X-windows, often known as windows, is a Linux mode in which the screen (monitor) can be divided into little “pieces” called windows, allowing a user to perform multiple tasks at once, go from one job to another conveniently, and see graphics in a pleasing manner. **Text terminal** : A text terminal is a monitor that can only display text and has no visuals or only a very basic graphics display. **Session** : The time between logging on and logging off of the system is referred to as a session. **Types of Shell Bourne shell** : The Bourne shell was one of the most common shells in early versions, and it quickly became the de facto standard. It was written at Bell Labs by Stephen Bourne. Every Unix-like system contains at least one shell that is Bourne shell compatible. The Bourne shell program’s moniker is “sh,” and it’s usually found at /bin/sh in the file system hierarchy. **C shell** : Bill Joy created the C shell for the Berkeley Software Distribution. It has a syntax similar to that of the C programming language. It’s mostly used for interactive terminals, but it’s also used for scripting and operating system management. Many interactive commands are available in the C shell. The KornShell (ksh) is included in most Unix/Linux/POSIX-compliant operating system installations in various versions such as ksh88, Korn Shell ‘93, and others. The Bourne shell (sh) is the oldest shell still in use; Unix systems may also feature the C shell (csh), Bash (bash), a Remote Shell (rsh), a Secure Shell (ssh) for SSL telnet connections, and a shell called tclsh, which is a GUI-based Tcl/Tk shell. 

Amity Directorate of Distance & Online Education 

183 

**Unix Operating System and Shell Programming** 

**Notes** 

upgraded, backward-compatible port of the standard command interpreter from Sixth Edition UNIX.” 

## **4.1 Introduction to Shell** 

A shell is a computer application that displays a command line interface that allows you to control your computer with keyboard commands rather than using a mouse/ keyboard/touchscreen combination to control graphical user interfaces (GUIs). 

### **4.1.1 Shell as an Interpreter, Keywords** 

The shell serves as a communication channel between the user and the kernel. When a user logs in, the login software validates the user’s username and password before launching the shell. A command line interpreter is referred to as a shell (CLI). It evaluates the commands entered by the user and arranges for their execution. The commands are programmes in and of themselves, and after they finish, the shell prompts the user again ( 0%  on our systems). 

before launching the shell. A command line interpreter is referred to as a shell (CLI). It evaluates the commands entered by the user and arranges for their execution. The commands are programmes in and of themselves, and after they finish, the shell prompts the user again ( 0%  on our systems). A skilled user can customise his or her own shell, and multiple shells can be used on the same machine. The tcsh shell is installed by default on all staff and students at the school. Certain aspects of the tcsh shell assist the user in entering commands. Filename Completion - If you type part of a command, filename, or directory name and then press the [Tab] key, the tcsh shell will automatically complete the rest of the name. If the shell discovers that the letters you typed are used in more than one name, it will beep, encouraging you to type a few more characters before clicking the tab key again. The shell saves a record of all the commands you’ve entered. Use the cursor keys to browse up and down the list or type history to see a list of past commands if you need to repeat a command. The shell command interpreter is the user’s and operating system’s command line interface. It’s the screen you’ll see after you’ve successfully signed into the system. You may use the shell to enter commands to run and to manage jobs that are already executing. You can also change the commands you’ve requested using the shell. **Different Shell Command Interpreters** The Bourne-Again shell isn’t the only command interpreter for shell commands. Indeed, it is based on the Bourne Shell (sh), which was created by Bell Labs’ Steve Bourne. This shell is the most ideal for building portable shell scripts and is available on all Unix variants. The Shell Scripting Course goes over this in detail. The Bourne-Again shell is the default shell that comes with most Linux-based systems (“bash”). Other notable shells include the C Shell (csh), which was created at UCB and is named after the C language’s syntax. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

184 

The TC Shell (tcsh) is a shell that extends the C shell. **Notes** The Korn Shell is a popular shell on most commercial Unix variants. It was written by Bell Labs’ David Korn and includes features from both the Bourne shell and the C shell. Finally, the Z shell is one of the most powerful and intriguing shells I’ve seen, despite the fact that it hasn’t been standardised on any distribution I’ve seen. The zsh shell utility combines the finest features of the csh line of shell utilities with the greatest features of the bourne or bash line of shell utilities. Looking at the prompt is a reasonably simple approach to figure out what shell you’re currently running. You’ll notice a dollar sign if you’re using a bourne shell or derivative. At the present, this is most likely what you’ll see at your bash prompt. If you’re using csh or tcsh, though, you’ll see a percentage indication. If you’re signed in as root or superuser, your prompt will almost always be a hash, regardless of your shell. The bash prompt: student@debian:~$ _ The tcsh prompt: student@debian:~% _ The root prompt: root@debian:~# _ The Command History within the shell Modern shells allow you to retrieve your command history, finish filenames automatically, and even correct mistyped commands. ● You can navigate through the history of commands you’ve entered in by using the up and down arrow keys. ● You can move the cursor on the command you’re presently entering by using the left and right arrow keys. ● The backspace and delete keys, respectively, will erase the character behind and beneath the cursor. ● The insert mode is the default at your bash prompt, which means that if you input a character anywhere on the line, it will be inserted there. ● If you then press the insert key, it will toggle the mode to overwrite mode, which means that whatever character is directly beneath your cursor will be overwritten. ● Tab completion is another handy function. This means you can use the tab key to finish a command or be offered a list of command choices that match what you’ve written so far. **Keyword** The shell is a programme that gives the user a command-line interface to use the operating system’s functionality. A shell script is a computer programme that performs specified functions. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

185 

Shell scripts are usually used to avoid doing the same thing over and over again. **Notes** Instead of entering in commands one after the other n times, you can construct a script to automate a series of instructions to be run one after the other. A typical script might look like this: #!/bin/bash echo “Welcome!! Please Enter Your Name” read name echo “Hello $name” Let’s break down the above code: #!/bin/bash The os is told which interpreter to use to execute the file by a line beginning with #! Shell interpreters include ksh, zsh (macOS), csh (C shell), ssh (secure shell), and others. The system is asked to use the bash interpreter in the line above. echo “Welcome!! Please Enter your Name” The echo keyword outputs the strings that are supplied to it as arguments. It sends the output to stdout. read name While the script is executing, the read command is used to receive input. When we wrote read name, it created a variable called name and filled it with the input. Because keywords are reserved terms with reserved meaning, they cannot be used as variable names. **Below areShell Keywords:** echo read set unset readonly shift export if fi else while do done for until case esac break continue exit return trap wait eval exec ulimit umask **Control-flow Constructs** If-else statements Simple if statement if [expression] statement if 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

186 

**Simple if-else statement Notes** if [expression] then command1 else command2 if **if-else_if-else statement** if [expression] then statement1 else [expression2] then statement2 else statement3 if Nested if statements if[expression1] then if [expression2] then statement1 else statement2 if else statement3 if **Switch-Case** A multiway branch statement is the switch statement. It makes it simple to route execution to different areas of code based on the expression’s value. For this, we have the case command in shell scripting. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

187 

case “$var” in **Notes** #case 1 pattern_1) statement_1;; #case 2 patter_2) statement_2;; case **Loops** Loops are strong tools that allow us to repeat a collection of commands. The commands are executed in a while loop until the condition is false. while condition do statement done For loop is an efficient way of writing loops. Syntax: for i in range do command done Break and Continue The keywords break and continue have the same meaning in any programming language. A break command can be used to stop a loop from running, and a continue command can be used to make the loop run the next iteration. **4.1.2 Shell Variables, Environment Variables and Keywords Shell Variables** The shell offers programming capabilities in addition to being an interface between users and the kernel and command processor. To put it another way, a shell can be thought of as a programming language. Variables are defined and used using a shell in the same way they are in any other language. The rules for creating variable names are fairly similar to those for creating filenames. To put it another way, variable names are made up entirely of alphanumeric characters and the underscore (_) character, with the first character being a letter. It’s important to note that the names are case sensitive. Shell variables are divided into three categories. There are three types of variables: system variables, local variables (sometimes known as user defined variables), and read-only variables. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

188 

# **Notes** 

HOME. 

/usr/mgv 

$ 

When the command cd is run without any arguments, it defaults to the value HOME. 

The IFS Variable:Tokens used by shell commands to parse a string into substrings such as a word (in the case of textual input) or a record into its component fields are stored in this variable (in the case of structured type of data input). The three whitespace tokens—space, tab, and newline—are the default tokens. Because all of 

**Environment Variables** During the boot procedure or immediately after logging in, system variables are set. The values of these variables have complete control over the working environment in which a user works. Environmental variables are another name for these factors. In a general sense, these are analogous to global variables. The values of these variables can be adjusted if necessary to create a user-friendly environment. These variables are only written in capital letters by convention. System variables include PATH, HOME, IFS, MAIL, SHELL, and TERM. The Variable PATH A list of folders in a specific sequence is stored in the PATH variable. Different directories are separated in this list by colons (:). The echo command can be used to see the current value of this variable, as illustrated below. $echo $PATH /usr/local/sbin:/usr/sbin:/usr/bin/X11:. $ When a command is issued, the shell looks for its programme in each of the PATH directories one by one. Because of the dot (.) at the end, it looks in the /usr/local/sbin directory first, then the /usr/sbin directory, then the /usr/bin/X11 directory, and lastly the current directory. The message command not found will be displayed if the programme for the command is not found in any of these directories. As seen below, you can add more directories to the PATH using an assignment statement (assigning values to variables is addressed in the following section). $PATH=$PATH:/new/dir $ After all of the directories in the previous PATH variable have been searched, the directory /new/dir will be searched. The HOME variable when a user logs in, he or she will be placed in the home directory by default. This directory is determined by the system administrator when a user’s account is created and is stored in the /etc/passwd file. The variable HOME stores the value of the home directory’s path. The echo command, as demonstrated below, can be used to find out this value. $echo $HOME 

Amity Directorate of Distance & Online Education 

189 

**Unix Operating System and Shell Programming** 

**Notes** 

these characters are non-printable, they can be read or validated with the od command, as seen below. 

|<br>– o<br>0000000 040|<br>|<br>011 012 012 <br>\t \n \n|<br># The option –b displays octal value<br> # of each character.<br> # The option -c displays the|
|---|---|---|
|<br>0000004<br>$|<br>|<br> <br># character itself.|



The first column of integers in the above output represents the relative offset from the start of the input. The number 040 is the octal equivalent of the space character’s ASCII value, 011 is the tab character, and 012 is the newline character. A newline character has been added. The echo command is responsible for this. 

The MAIL Variable: The absolute pathname of the file containing the user’s mail is stored in this variable. This file’s name is usually the user’s login name. /usr/spool/mail/ $LOGNAME is usually the value kept in this variable. The SHELL Variable: The name of the user’s shell software is stored in this variable as an absolute pathname. The echo command can be used to determine the value of the variable SHELL, as illustrated below. $echo $SHELL /bin/bash $ The default shell is really set by the system administrator when a user’s account is created. The user can alter his or her shell by changing the value of the SHELL variable if necessary. The TERM Variable: This variable holds the information regarding the type of the terminal being used. If TERM is not set properly, utilities like vi editor will not work. The terminal type could be either ansi type or vt100. There is no default value for TERM. It is the user’s responsibility to set it. Normally, the terminal type is set in the user’s.profile file with a relevant statement. The username is stored in the LOGNAME variable. The current time zone information is stored in the variable TZ. The system determines and uses its value. The primary prompt value ($, in general) is stored in variable PS1, whereas the secondary prompt value (>, the right chevron, in general) is stored in variable PS2. **Local Variables** Local variables in the shell are variables that are unique to a single user’s shell and that no other Unix process understands or needs to know about. These variables are also known as user-defined variables because they are defined and utilised by specific users. During the execution of a shell script, these variables are only present for a short period. To put it another way, they are only available to the user’s shell environment and not to other scripts or processes. For example, one could set the value of a variable called sum to whatever he wants. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

190 

Variable name construction rules Shell variable names, as previously stated, are made up entirely of alphanumeric characters and the underscore (_) character, with the first character being a letter. The shell is case-sensitive, as is customary. Variables SUM, SUM, and SUM for example, are not the same. Creating and defining a shell variable: The equal to (=) operator is used to define a shell variable with no spaces on either side. A variable definition’s general format is shown below. variable=value Below are several instances with explanations in the form of comments. $x=37 #assigns 37 to x $PS1=+ #changes the primary prompt to + +TERM=vt100 #sets the terminal variable to vt100 + Because ps1 has been changed to + in the preceding examples, the last two lines begin with +. Additionally, if the value to be assigned to a variable contains a space or new lines, it must be quoted, as illustrated in the example below. $PS1=”You are here” It should be emphasised that properly defining a shell variable is not required. To put it another way, a new shell variable can be used immediately. A null string will be the default value for such a variable. A shell variable’s kind The type of all shell variables is string. In other words, the ASCII format is used to record the values of variables. Naturally, all shell variables are initialised as null strings by default. As a result, there is no need to type declare or initialise shell variables while writing shell applications. Taking a look at a shell variable By prefixing the variable name with a $, shell variables are evaluated. Unless the $ is despecialised, all words preceded by a $ are identified and evaluated as variables when the shell reads a command line. The following are two examples. $x=37 $echo $x 37 

# **Notes** 

$x=37 $echo $x 37 $echo $xyz # Since xyz was not initialized, # null string will be the output. $ 

As seen in the following example, variables are concatenated by inserting them next to each other. 



<!-- Start of picture text -->
$x=Venkatesh ; y=murthy<br>$z=$x$y<br>$echo $z<br>Venkateshmurthy<br>$<br><!-- End of picture text -->

Amity Directorate of Distance & Online Education 

191 

**Notes** 

**Unix Operating System and Shell Programming** 

$pn=usr/mgv/progs/data` $cd $pn pmd� /usr/mgv/progs/data Shell variables can be valuable in speeding up the user’s interaction with the system, as seen in the example below. Instead of a long pathname, merely pn can be used. 

### **4.1.3 Shell Script and Execution Methods** 

Scripting languages have the advantage of working at a higher level than compiled languages, allowing them to interact with things such as files and directories more readily. They have the disadvantage of being less efficient than compiled languages. The trade-off is usually worth it; it can take an hour to write a simple script that would take two days to code in C or C++, and the script will usually run quickly enough that performance will not be an issue. Awk, Perl, Python, Ruby, and the shell are examples of scripting languages. 

Scripting languages have the advantage of working at a higher level than compiled languages, allowing them to interact with things such as files and directories more readily. They have the disadvantage of being less efficient than compiled languages. The trade-off is usually worth it; it can take an hour to write a simple script that would take two days to code in C or C++, and the script will usually run quickly enough that performance will not be an issue. Awk, Perl, Python, Ruby, and the shell are examples of scripting languages. Shell scripts can be written once and used across a variety of Unix systems because the shell is universal among Unix systems and the language is standardised by POSIX. The following are some of the benefits of using a shell script: **Simplicity** The shell is a high-level language that allows you to express complex operations in a simple and concise manner. **Portability** You have a fair probability of being able to move your script to multiple systems unchanged if you only use POSIX-specified features. **Ease of Development** In most cases, you can develop a powerful, helpful script in a short amount of time. **A Simple Script** Let’s begin with a basic script. Assume you want to know how many people are currently logged in. The who command displays who is currently logged in: $ who george     pts/2        Dec 31 16:39    (valley-forge.example.com) betsy      pts/3        Dec 27 11:07    (flags-r-us.example.com) benjamindtlocal      Dec 27 17:55    (kites.example.com) jhancock   pts/5        Dec 27 17:55    (:32) camus      pts/6        Dec 31 16:22 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

192 

tolstoy    pts/14       Jan  2 06:42 On a large multiuser system, the listing may scroll off the screen before you can count all of the users, which is tedious to do every time. This is an ideal situation for automation. What’s missing is a means to keep track of how many people are using it. The wc (word count) software, which counts lines, words, and characters, is used for this. We’ll use wc -l to count only lines in this case: $ who | wc -l Count users 6 The | (pipe) symbol establishes a pipeline between the two programmes, with the output of one becoming the input of the other. The number of users logged in is printed by wcas a consequence. The following step is to isolate this pipeline into its own command. You do this by typing the commands into an ordinary file and then using chmod to make the file executable: $ cat >nusers Create the file, copy terminal input with cat who | wc -l Program text ^D Ctrl-D is end-of-file $ chmod +x nusers Make it executable $ ./nusers Do a test run 6 The typical development cycle for short one- or two-line shell scripts looks like this: you start by experimenting on the command line. Then, once you’ve figured out the 

# **Notes** 

The typical development cycle for short one- or two-line shell scripts looks like this: you start by experimenting on the command line. Then, once you’ve figured out the right incantations for the job, you’ll put them in a separate script and make it executable. From now on, you can use that script directly. 

When the shell executes a programme, it instructs the Unix kernel to create a new process and run the specified programme in it. For compiled applications, the kernel knows how to achieve this. Because our nusers shell script isn’t a built programme, it will fail to start when the shell requests the kernel to do so, returning a “not executable format file” error. When the shell receives this error, it responds, “Aha, it’s not a compiled programme; it must be a shell script,” and then proceeds to run the programme using a new copy of /bin/sh (the normal shell). 

Amity Directorate of Distance & Online Education 

##### **Unix Operating System and Shell Programming** 



<!-- Start of picture text -->
193<br><!-- End of picture text -->

When there is just one shell, the “fall back to /bin/sh” method is very useful. **Notes** However, because most Unix systems now have several shells, a way to inform the Unix kernel which shell to use when running a shell script is required. In fact, having a universal method that allows you to directly execute any programming language interpreter, not just a command shell, is advantageous. This is accomplished by using a special first line in the script file, which starts with the characters #!. When the first two characters of a file are #!, the kernel looks for the entire pathname of an interpreter to use to run the programme in the remainder of the line. (Any whitespace in between is ignored.) In addition, the kernel looks for a single option to send to that interpreter. The interpreter is invoked by the kernel with the supplied option and the rest of the command line. Assume you have a csh script named /usr/ucb/ whizprog with the following initial line: #! /bin/csh -f Furthermore, assume that the shell’s search path includes /usr/ucb (described later). The command whizprog -q /dev/tty01 can be used by a user. The #! line is interpreted by the kernel, and csh is invoked as follows: /bin/csh -f /usr/ucb/whizprog -q /dev/tty01 Any interpreted language can be easily invoked using this approach. It’s an excellent approach to run a standalone awk programme for example: #! /bin/awk -f awk program here #! /bin/sh is a common starting point for shell programmes. If your /bin/sh isn’t POSIX-compliant, use the path to a POSIX-compliant shell. There are a few low-level “gotchas” to be aware of: ● The maximum length of a #! line on contemporary systems ranges from 63 to 1024 characters. It’s best if you can keep it under 64 characters. ● The full pathname of the command is included in the “rest of the command line” that is provided to the interpreter on some systems. On others, it does not; the command line is delivered to the programme exactly as input. As a result, scripts that look at command-line parameters can’t rely on the complete pathname being there being portable. ● If an option is available, don’t use any trailing whitespace after it. It will be passed together with the option to the requested programme. ● To launch an interpreter, you must know the complete pathname. Because various vendors put items in different places (e.g., /bin/awk versus /usr/bin/ awk), this can inhibit cross-vendor portability. ● Some shells will understand #! on old systems that don’t have it in the kernel, and they may be finicky about the presence or absence of whitespace characters between the #! and the interpreter’s name. The behaviour of #! is left “unspecified” in the POSIX standard. This is the standardese way of saying that a feature like this can be used as an extension while still remaining POSIX-compliant. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

194 

Each subsequent script in this book begins with a #! line. The updated nusersprogramme is as follows: $ cat nusers Show contents #! /bin/sh -                        Magic #! line who | wc -l                         Commands to run **Shell Script Execution Methods** A shell script can be run in four different ways. As mentioned below, each way has its own meaning. **Execute Shell Script Using File Name** Use the relative or absolute path to execute the shell script file name, as illustrated below. $ cd /home/sathiya $ ./scriptfile (or) $ /home/sathiya/scriptfile **Execute Shell Script by Specifying the Interpreter** Also, as seen below, you can run a unix shell script by specifying the interpreter in the command line. **Execute using sh interpreter** $ shscriptfile **Execute using bash interpreter** $ bash scriptfile Regardless of what is used as shebang, the interpreter you provide will be utilised 

# **Notes** 

Regardless of what is used as shebang, the interpreter you provide will be utilised to execute the code. Any interpreter will suffice (sh, ksh, bash, csh etc.,). 

#### **Execute Shell Script Using ../ (dot space dot slash)** 

When you use “dot space dot slash” to run a shell script, it will run in the current shell instead of forking a new one, as demonstrated below. 

$ . ./scriptfile 

In other words, this prepares the environment for you by executing the commands listed in the scriptfile in the current shell. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

195 

Whenever we make a modification to the.bashrcor.bash profile, we usually use this **Notes** approach. i.e., after making changes to .bashrc or .bash profile, we can either logout and login to see the changes, or we may use “dot space dot slash” to run.bashrc or .bash_profile without having to logout and login. $ cd ~ $ . ./.bashrc $ . ./.bash_profile Execute Shell Script Using Source Command The. (dot) command is a synonym for the built-in source command. If you don’t want to use the “dot space dot slash” approach, you can use the source command, which is the same as the “dot space dot slash” method. $ source ~/.bashrc **4.2 Basics of Shell Programming** Shells such as bash and korn in Linux allow programming constructs that can be saved as scripts. Many Linux commands are scripted as a result of these scripts becoming shell commands. To understand how their servers and applications are started, upgraded, maintained, or uninstalled, and to comprehend how a user environment is constructed, a system administrator should have a basic understanding of scripting. **4.2.1 Redirection, Pipes Redirection** A programme receives input from any source via standard input (the keyboard is the default source) and outputs to any destination via standard output (the display screen is the default destination). It is possible to change the source, which is where a programme receives its input, as well as the destination, which is where the programme sends its output. Redirection is a mechanism for changing the input source and/or output destination. The following operators are used to do redirection in Unix. ● < input redirection. ● > output redirection. ● >> output redirection with appending. ● | connecting the output of one command as input to another command Using the (less than) operator, the input source is redirected (to something other than the default, which is the keyboard). The > (greater than) or >> (twice greater than) operators are used to redirect the output destination. The shell prefixes the redirection operators and > with the file descriptors 0 and 1, respectively. When the file descriptor 2 (which represents the standard error file) is necessary, it must be indicated explicitly. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

196 

A program’s output can be redirected using the > or >> operators. The usage of > causes destination files to be overwritten. The current output will be appended to an existing file when >> is used. If the destination file does not exist, it is created in either scenario. It’s vital to remember that redirections are handled by the shell. The input has been diverted from a file called sample in the following example. The file name is not displayed because the shell (not the command) accesses the file. $wc <sample 320 103 $ The output has been routed to a file called newsample in the following example. $wc samp[le > newsample $ In a single command line, you can use both the < and > redirection operators. Despite the fact that such combinations are possible, the sequence in which the input and output files are provided is not limited, as illustrated in the following example. $wc< sample >newsample Or $wc>newsample< sample Or $ >newsample< sample wc When commands like the ones listed above are issued, the input redirection operator will be handled first, followed by the > operator. This is because the < operator takes precedence over the > operator in such situations. By explicitly forwarding errors or messages to the file descriptor 2, as illustrated in the following example, errors or messages can be kept entirely in a file. $cat sample 2>errorfile Or $cat sample 2>>errorfile 

# **Notes** 

$cat sample 2>>errorfile 

It should be noted that there should be no blanks between the file descriptor and the redirection operator whenever file descriptors are used in a command line. As a result, there is no blank between 2 and > in the first case and 2 and >> in the second case in the aforementioned example. 

Here are a few more illustrations. The concept of redirection can be better understood by looking at these illustrations. 

1. $wc sample 

320 103 sample 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

197 

$ **Notes** The input file name has been specified manually in this case, while the output file has been selected by default. The filename sample is presented as normal when the wc command opens the file. 2. $wc I am the wc command i count characters, words and lines With options I can also make selective count <ctrl-d> 3 18 100 $ No unique input filename has been utilised in this example. As a result, it obtains its input from the keyboard, which is the default standard input. The input has been taken as whatever is written in at the terminal till a new line is entered in. By default, the output file has been taken. The output does not include the filename. This is due to the fact that the shell has already opened the file (not the command). 3. $ cat conf > meetings $ The contents of the conf file are copied into the meetings file in this example. The meetings file is generated if it does not already exist. If a file named meetings already exists, it will be rewritten. 4. $cat conf >> meetings $ If the meetings file already exists, the contents of the conf file are appended to it. The meetings file will be generated if it does not already exist. **Pipes** One of Unix’s advantages is that each command completes a tiny task entirely and quickly. To complete a lengthy task, a series of similar orders must be executed one after the other. Consider a scenario in which a user wants to know how many people are now utilising the system. Normally, this is done by first saving the who output to a temporary file and then using the wc command to count the number of lines in that temporary file, as shown in the following example. $who > temp $wc �1 > temp # 4 is just a typical value S 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

198 

Is it possible to send the output of the who command directly to the wc command **Notes** as input, bypassing the need for a temporary file? Yes, utilising the redirection notion and an operator called the pipe operator, this is possible. A pipe is a general technique for connecting or redirecting the output of one programme as the input to another programme directly (without the use of any temporary files in between). As depicted in Fig below, a pipe can be thought of as a pseudo file that connects two running applications (processes). The pipe, to be precise. the pipe symbol the pipe command1 command2 acts as an output acts as an input file to command1 file to command2 **Figure: The pipe** When a pipe-based connectivity between two programmes is established, the following happens. ● The programme to the left of the pipe (command1) treats the pipe as if it were an output file and uses it as such. ● The programme (command2) to the right of the pipe treats the pipe as if it were an input file. The pipe sign is represented by the special character | (vertical bar). The previous illustration’s series of commands can now be written as follows. $who | wc -1 4 # 4 is just a typical value The output of the who command becomes the input to the wc command when the above command line is run. The wc command’s output is displayed on the monitor. Pipes can be used to connect more than two commands, as seen in the example below. The grep command takes all lines in the output of the who command that contain the word murthy and passes them to the wc command as input. $who | grep murthy | wc –1 2 # 2 is just a typical value In the preceding example, the command sequence counts the number of lines containing the word murthy that are currently active users of the system. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

199 

A pipeline is a set of commands that are established using one or more pipes. **Notes** A long pipeline can be made more readable by typing one command per line, with the pipe operator as the last character on each line, as shown in the example. $who | grep murthy | 2 $ # 2 is just a typical value The value of the shell’s default secondary prompt, PS2, is represented by the > symbol, which is not the file redirection operator. Actually, commands have no idea what a pipe or pipeline is. The shell is responsible for establishing the necessary connections between instructions in a pipeline. When the shell encounters a command pipeline, it starts all of the commands in the pipeline practically simultaneously. Consider the following command: $who | wc –l. Both the who and wc command programmes are active at the same time. Who will write its output to wc’s standard input, while wc will read from who’s standard output. If the pipe becomes full, who waits for wc to read from it, and if the pipe becomes empty, who waits for wc to write into it. As a result, a pipe acts as an interprocess communication agent. A close examination of the preceding material indicates that there is some parallelism in the execution of distinct instructions in a pipeline. Pseudo-parallelism is the term for this form of parallelism. The following are two advantages of using a pipe: ● In a command line, more than one command can be combined. ● As a background process, a command line with a large number of commands can be run. **4.2.2 Pattern Matching, Command Substitution Pattern Matching** We can consider notions like ‘all files with the suffix.c’ or ‘all parameters to the command that are three characters long and begin with a digit’ using pattern matching notation. The shell employs pattern matching in a variety of scenarios, which we will discuss when we come across them. If the shell meets a word that contains any of the symbols below (unless they are ‘escaped’ by being preceded by a backslash or contained within (single) quotes), the shell will terminate. ?*[ The programme will then try to match that term to filenames in the current directory or absolute pathnames (if they start with /). A? matches any single character, * matches anything, and [initialises a list of characters that it matches. If the term starts with a * or a?, it will only match filenames that do not begin with a dot in the current directory. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

200 

When the shell has figured out which filenames the term corresponds to, it will replace it with all of those names. Try: $ echo * Because * matches anything, it will match any files in the current directory. NOTE that echo * will not format filenames into neat columns, and the output may be longer than your terminal’s width, with the result looking identical to ls. Assume you have a file called mycommand. $ echo m* Because m* matches all filenames in the current directory that begin with the letter m, all of those filenames, including mycommand, will be displayed. **Example:** use 1s –1d to list all ‘dot’ files in your home directory. Solution: use 1s –1d, but instead of giving it argument  ̅  or $HOME to list files in your home directory, you must isolate only those whose names commence with a dot. The ‘dot’ files in your home directory will each be matched with either ̅/.* or $HOME/.* and one solution is therefore: $ 1s –1d $HOME/.* A * matches any number of characters, but a? matches only one character, but is otherwise used in the same way as *. $ echo ???? will show all filenames containing four characters in their names in the current directory (but do not commence with a dot). ??? would not match a/b since pattern matching does not extend to subdirectories of the current directory. **Example:** How many directories or files located in the root directory have names three characters long? Solution: Use pattern matching and 1s to select the files and wc -w to count them. 

# **Notes** 

M- DM  ¿¿/ sI $ 

On a UNIX system, many files have a specified suffix, which is a string of characters at the end of the filename. Some filenames have additional meaning — take for example, the files in /lib, which contain files of the form libsomething.a, which are library files utilised by the C compiler. Pattern matching is useful for identifying files with names that are known to be of a certain’shape.’ 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

201 

**Example: Notes** Display detailed information on all files in the current directory with the .c suffix. Solution: Using 1s -1, we need to give it as arguments those files with suffix .c, and the pattern *.c will match precisely those files: $ 1s -1 *.c Between the symbols [and] is a list of characters or one or more expression ranges, possibly preceded by the! (exclamation mark) character. A range, represented by two characters separated by a hyphen, refers to any characters that are lexically between (and including) those two. As a result, [m-q] matches any lower-case letter in the range of m to q inclusive. It’s worth noting that in a range, the character to the left of the hyphen must lexically precede the character to the right, else the range will match nothing. The! signifies that any single character not specified between the brackets will match the term. Simple patterns are shown in the table below. **Table: Simple patterns** [abc] matches a or b or c [1-z] matches all lower-case letters 1 to z inclusive [A-Cb-k] matches upper-case letters A to C and lower-case b to k [XYa-z] matches X and Y and any lower-case letter [-a-z] matches any lower-case letter or a hyphen [!0-9] matches any character that is not a digit **Example:** List all commands stored in /bin whose names consist of two characters, the second one being a vowel. Solution: Use 1s with an argument which will match this pattern.? matches a single character, and [aeiouAEIOU] matches any vowel, thus: $ 1s /bin/?[aeiouAEIOU] Example: Create a script that will delete all files in the current directory with the suffix.o, prompting you to confirm that you want to delete each one and confirming that it has been gone. **Solution** : these files are matched by *.o, and we can pass the files one-by-one to rm –1 using a for loop. rm yields exit status 1 if it fails to remove its argument. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

202 

for i in *.o # Loop through files **Notes** do if rm -i $i # If deleted ... then echo File $i deleted # confirm this ... else echo File $i not deleted # otherwise not fi done We could not simply have used rm -i *.o since we would then have been unable to generate the ‘confirmation’ message. **The case statement** Case is a statement that requires pattern matching. It works by beginning with case expression in A statement that involves pattern matching is case. It works by starting off with case expression in where expression has a value (and would typically be a variable preceded by $). Following that, there is a sequence of pattern) command-list; and the case statement is terminated with esac. The value of expression is calculated, and the first of the matching patterns is given the command-list below. For instance, a very basic version of the command file that only looks at the suffix of its first argument would look like this: case $1 in *.c) printf "%s: %s\n" "$1" "c program text" ;; *.a) printf "%s: %s\n" "$1" "archive library" ;; *.0) printf "%s: %s\n" "$1" "object file" ;; *) printf "%s: %s\n" "$1" "unknown type" ;; esac Patterns in case statements are matched with the expression at the beginning of the case statement, not with any filenames. However, if a pattern appears within a command-list in a case statement, it is matched to filenames just like previously. The script below lists the files in the current directory; however, it asks if you want to include the ‘dot’ files: echo "List dot files as well? " # Prompt user read YESORNO # Read reply case "$YESORNO" in # Check reply [Yy]*) 1s * .* ;; # Commence with a Y? [Nn]*) 1s * ;; # Commence with an N? *) echo "Sorry, don't understand";; esac Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

203 

**Notes** 

It’s worth noting the technique for asking the user a yes/no question here: the answer is expected to begin with a Y or an N, in upper or lower case, and that’s enough. As a favourable answer, this script would cheerfully take the input Yqwerty. Instead of [Yy]*, the pattern would be [Yy][Ee][Ss] if the user had to input exactly the word YES. 

#### **Example:** 

Wtite a script named compile to take a single argument representing the name of a program written in a high-level language, and then compile that program using one of cc (for C), pc (for Pascal) or f77 (for FORTRAN). File suffixes. c, .p and .f respectively are assumed to indicate the language type. Solution: We need to check the file suffix using a case statement. # First, check we do have a single argument case $# in 1) ;; *) echo "$0: Incorrect number of arguments";; esac # Now examine the suffix of argument 1 case $1 in *.c) cc $1 ;; *.p) pc $1 ;; *.f) f77 $1 ;; *) echo "Unknown language";; esac Instead of duplicating the line (or lines) of instructions, you can combine the two (or more) patterns if the same command is required for both. As a result, the pattern sam|chris would match either sam or chris. **Example:** Write a script to read in a string representing a telephone number as dialled from the UK, and indicate whether it is an oversease number (commencing 00 or 010), a value added number (commencing 0898 or 0891), a freephone number (commencing 0800), a service number (three digits commencing with a 1) or a national code (ten digits commencing 0 or eleven digits commencing 01). **Solution** : We could use many if statements, but the script would be very mesay. This is the sort of problem for which a case statement is ideal. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

204 

# **Notes** 

### **4.2.3 Setting Positional Parameters (Set Command), Shift** 

#### **Setting Positional Parameters** 

Information can be passed to a shell application in the form of command line arguments, just like it can to C and Perl programmes. These command line arguments are known as positional parameters in shell programmes. Obviously, giving values to a shell script in this manner is a non-interactive way. The first argument is passed on as parameter no 1, the second argument is given on as parameter no 2, and so on. 

Arguments supplied using a shell script are referred to as positional parameters because the first argument is passed on as parameter number 1. These parameters are 

# Prompt user and read in the number printf "Input phone number: " read N # Examine the various patterns that might match N case $N in 00*1010*) echo "International" ;; 0898*|0891*) echo "Value added" ;; 0800*) echo "Freephone" ;; 1??) echo "Service number" ;; 0?????????) echo "National code (pre 1995)" ;; 01?????????) echo "National code (after 1995)" ;; *) echo "Unknown code" ;; esac **Command Substitution** It’s possible to run a command within a command on Unix. The date command for example, can be used within the echo command by writing the following command line. $echo Today the date is 'date' Today the date is Fri Oct 3 16:25:00 IST 2002 $ The command to be run (in this case, date) within another command (in this case, echo) must be written within a pair of backquotes (“), as demonstrated in the preceding example. While parsing the echo command’s parameters list, the shell treats the backquoted words as a command, runs it, and replaces the result of that execution at the corresponding location in the parameters list. Command substitution is the term for this procedure. The command substitution in Korn shell is done by using a $ sign followed by the command enclosed in parenthesis, as shown below. Today the date is Fri Oct 3 16:25:00 IST 2002 $ 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

205 

actually saved in special shell variables. There are nine variables like this that capture **Notes** and store values from a command line. These are $1, $2, $3, $4, $5, $6, $7, $8, and $9. The first argument is stored in the $1 variable, the second in the $2 variable, and so on. The arguments are referred to as positional parameters because they are assigned as values to the special variables $1, $2, $3, and so on, depending on their actual places in the command line. Positional parameters $0 $1 $2 $3 the prompt $cat filel file2 file3 command line the command the command arguments **Fig: Positional Parameters The $0 Variable** $0 is a special shell variable that stores the programme name and the parameter number 0 (zero). **$#, $* and $@ Variables** In addition to the special variables already stated, the shell uses three more special variables. They are $#, $*, and $@, respectively. The $# variable keeps track of the total amount of arguments, or parameters. The list of all arguments is kept in the $* variable. It’s worth noting that the $# variable is equivalent to argc in C, while the $* variable is identical to argv[]. The $@ variable, like $*, stores a list of all the arguments in the command line. When these variables $* and $@ are used within quote marks, the contents of $* are treated as a single string, whereas each of the arguments in $@ is quoted separately and treated as a separate string argument. **Understanding Positional Parameters** The script pos par.sh takes any number of inputs and displays the contents of all special variables as well as some positional parameters. The special variables as well as the positional parameters can be better understood by studying this script and its results. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

206 

**Notes** $cat pos_par.sh clear echo echo Program name is :$0 echo The number of arguments are $# echo The arguments are $* echo The first argument is $1 echo The second argument is $2 and so on. echo Done echo $ The following is the output of a sample run of the above programme pos par.sh. $chmod u+x pos_par.sh # making the script executable $pos_par.sh mgv hmk dvm # a blank line Program name is :pos_par.sh The number of arguments are 3 The arguments are mgv hmk dvm The first argument is mgv The second argument is hmk and so on. Done # a blank line $ **Difference between $* and $@** The distinction between the $* and $@ special variables is demonstrated in the following example. It is assumed that the files fa, fb, and fc are present in the current working directory. $cat pos_par1.sh #More than one existing file name to be given at the command line ls "$*" ls "$@" $ When the preceding script is run with the existing filenames fa, fb, and fc as parameters, the following output is obtained. $sh pos_par1.sh fa fb fc Is: fa fb fc: No such file or directory fa fb fc $ 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

207 

Because of the special variable “$*” in the preceding sample, the first ls command **Notes** sees all of the command line parameters as a single argument “fa fb fc,” which obviously does not exist, and so an error message is displayed. The second ls command, however, treats the command line arguments as independent arguments “fa”, “fb”, and “fc” due to the special variable “$@”. As a result, there is a report on the existence of these files. **The set Command: Assigning Values to Positional Parameters** The values of a script arguments are automatically assigned to positional parameters. It should be noted that the equal to (=) operator cannot be used to set values to positional parameters. The set command, on the other hand, can be used to assign values to positional arguments, as demonstrated in the following example. $set friends in need are friends indeed. $ Friends are assigned to the parameter $1, in to the parameter $2, need to the parameter $3, and so on when the above command line is run. The echo command, as seen below, can be used to verify these assignments. $echo $1 $4 $6 friends are indeed. $ **Positional Parameters and Excess Arguments** In some cases, more than nine parameters can be given in a command line. As a result, the nine positional parameters are assigned extra values. The following is an example of how to allocate surplus arguments to positional parameters. $set Everyone has the capacity to learn from mistakes. He learns a lot from experience. $echo $1 $2 $3 $4 $5 $6 $7 $8 $9 $10 $11 Everyone has the capacity to learn from mistakes. He Everyone0 Everyone1 $ In the above example an attempt to echo the value of $10 has resulted in Everyone0 ($1’s value and a zero) and the value of $11 has resulted in Everyone1 ($1’s value and a 1). Such situations are handled using the shift command. **The set Command without Arguments** When used without any argument this command displays the contents, the system variables that are either local or exported in an order as shown. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

208 

$set CDPATH=:/users/mgv:/usr/spool EDITOR=/bin/vi HOME=/usr/mgv IFS= MAIL=/usr/spool/mail/$LOGNAME PATH=/usr/local/sbin:/usr/sbin:/usr/bin/X11:. $ **The set Command with Options** This command accepts a variety of options, including –x, –v, – –, and others. Debug shell programmes with the –x and –v arguments. **The set Command and the – – Option** In some cases, the set command’s arguments are passed on using command substitution. This method can be prone to errors at times. Using the special option – –, you can avoid such a predicament (double hyphen). The following two examples, together with the discussion that follows, will help you better grasp the unique conditions in which - – is utilised. **Example 1** $is –1 myfile –rwxr–xr–x 1 mgv  csd   24 june 25         13:06                myfile $set   ‘Is   –1 myfile’ –rwxr–xr–x: bad options $ **Example 2** $set ‘grep murthy student.1st’ CDPATH=:/users/mgv:/user/spool 

# **Notes** 

$set ‘grep murthy student.1st’ CDPATH=:/users/mgv:/user/spool EDITOR=/bin/vi HOME=/usr/msv – – – – – – – – $ 

The assignment of the first field of the long listing to the parameter $1, the second field of the long listing to the parameter $2, and so on is anticipated in the first example above. However, the - (hyphen) character appears as the first character in the output of 

Amity Directorate of Distance & Online Education 

209 

**Unix Operating System and Shell Programming** 

**Notes** 

the ls –l myfile command. This hyphen character is interpreted by the set as indicating the presence of an option. However, the character that comes after – (the hyphen) is not an acceptable option in this circumstance. As a result, the report on bad options is provided. 

The goal in the second example was to assign different positional parameters to the various fields of the selected record and then use them as needed. The search fails in this situation because the pattern murthy does not exist in the student.lst database file. There will be no arguments given to the set. As mentioned in the preceding section, this causes the set to display the contents of all system variables in alphabetical order. Clearly, this was not anticipated. The – – option was created to avoid the two specific scenarios mentioned above. The two instances above can be written correctly as shown below. $set –- `ls –1 myfile $set – - `grep murthy student.lst **shift Command** Due to the fact that there are only nine positional parameters, a command line can only have a maximum of nine arguments. If a command line contains more than nine arguments, no error is shown. However, as seen in the preceding section, the behaviour will be equivocal. The shift command is used to deal with situations like this. The shift statement, when used, shifts the values supplied to positional parameters to the left by an integer value specified as the shift statement’s argument. As a result, the statement $shift 5 shifts the argument values five positions to the left. The first five values are shifted out, and the sixth value is assigned to $1, the seventh value to $2, and so on. It should be noted that when using the shift command to shift particular numbers, the shifted values are lost. The following is an example of how to utilise the shift command. This example should be studied in conjunction with the previous one. $shift 5 $echo $1 $2 $3 $4 $5 $6 $7 $8 $9 learn from mistakes. He learns a lot from experience. $ The shift command, when used without an argument, moves the contents of the positional parameters one place to the left. **4.2.4  Assignment Statements, Arithmetic, Logical and Relational Operators, Read, Echo Arithmetic, Logical and Relational Operators** Arithmetical operators aid in the creation of logical conditions or expressions used in conditional statements and loops, whereas logical operators aid in the creation of logical conditions or expressions used in conditional statements and loops. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

- 210 **Unix Operating System and Shell Programming** The list of arithmetic and logic operators is as shown in below table: 

- **Notes Table: Arithmetic and logical operators** 

- Operator Description Operator Description Operator Description Operator Description Unary plus + Add != Comparison for && Logical 'AND' non-equality 

- Unary minus Subtract B~ Pattern matching II Logical 'OR' 

- Operator Description Operator Description Operator Description OperatorDescription !~ Binary inversion << Left shift & Bitwise 'and" ++ Increment (one's complement) Multiply >> Right shift ^ Bitwise Decrement 'exclusive or' 

- 一 

- Divide Comparison Bitwise Assignment for equality 'inclusive or' 

- % Molo Arithmetic operators such as +, -, and * are used to write arithmetical expressions, 

- bitwise operators (<>, &) are used to operate on bits of specified integers, and logical operators (AND, OR) are used to combine logical expressions. **Example:** The script below checks if the two words are present in the given file, with the 

- words and file being supplied as command line arguments. checkwords.ksh #!/bin/ksh if grep $2 $1 || grep $3 $1 then print "The words $2 or $3 exists in the file $1" 

- fi Output $ cat school.txt 101 Anil 75 102 Chirag 82 103 Kanika 70 104 Naman 88 105 Suman 68 106 John 88 $./checkwords.ksh school.txt chirag Naman 102 Chirag 82 The words Chirag or Naman exists in the file school.txt We must remember the following two points when utilising logical expressions 

- containing instructions associated with the logical AND operator (&&) or the logical OR operator (||): ● If the two commands are linked by the logical AND operator, the shell will only run the second command if the first command returns a true value. 

- ● If the two commands are linked by the logical OR operator, the shell will only run the second command if the first one returns a false value. 

- Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

211 

**Relational Operators Notes** The relational operators are mostly used for object comparison. The operators indicated in the table below can be used to compare two numerals. Operator Description -eq equal to -ne not equal to -1t less than -gt greater than -1e less than or equal to -ge greater than or equal to **Example:** The test command is used in the following shell script to see if the command line arguments are provided to the script. checkargs.ksh #!/bin/ksh if [[ $# -eq θ]] then print "No command line arguments are passed" fi Output $./checkargs.ksh No command line arguments are passed $./checkargs.ksh a.txt $ To see if any command line arguments are supplied to the script, the parameter $# is compared to the relation operator -eq. The value of the command line parameters will be 0 if none are supplied to the shell script, resulting in the message No command line arguments are passed. **Read** The read command is used to give interactive input to a shell programme (script). This command only reads one line before assigning it to one or more shell variables. The script below is found in a file called readname.sh. This script simply reads a name from the keyboard and shows it on the monitor. $cat readname.sh echo what is your name\? read name echo The name is $name. $ When a read command is encountered, the shell waits or pauses for the values to be input and a carriage return. Just before a read statement, an echo command is used 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

212 

to provide a request prompt for providing the required information. Otherwise, the user may be unaware of the reason for the system’s pause. The file readname.sh is run after it has been granted execute permission, as seen below. $chmod u+× readname.sh $readname.sh what is your name ? murthy The name is murthy. $ **echo** Messages are shown using the echo command. It comes particularly handy when creating interactive shell programmes. It accepts zero, one, or more arguments. Arguments can be specified as a string within a pair of double quotes or as a series of individual symbols (“ “). The following are some examples. 1. $ echo #A Blank line is displayed 2. $ echo I am studying computer science. I am studying computer science. s 3. $ echo I am studying computer science. I am studying computer science. $ 4. $ echo "I am studying computer science." I am studying computer science. 5. $ echo The home directory is SHOME The home directory is /usr/mgv The echo command without an argument prints a blank line (Example 1). As can be seen from Examples 2 and 3 above, if there are extra spaces between the arguments, they are adjusted and the output is printed in a standard form, with just one blank between the different arguments. However, when the message is given in the form of a string argument, the message is printed as it is. In other words, when a string 

# **Notes** 

The echo command without an argument prints a blank line (Example 1). As can be seen from Examples 2 and 3 above, if there are extra spaces between the arguments, they are adjusted and the output is printed in a standard form, with just one blank between the different arguments. However, when the message is given in the form of a string argument, the message is printed as it is. In other words, when a string is given as an argument, it is printed without the adjustment of the blanks as shown in Example 4 above. As seen from the last example, if an evaluatable argument is given, it is first evaluated and its value is printed along with the other arguments. This command is chiefly used to write output statements in shell programs. It is important to note that the execution of an echo statement always returns a true exit status. 

### **4.2.5 Shift, Meta Characters** 

^—The Circumflex or Caret Character: This metacharacter is used to find and extract lines or records that start with a particular pattern. If you want to search and extract all the lines or records that start with the word Murthy for example, the search 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

213 

pattern will be ‘^Murthy.’ It’s worth noting that quote marks are used to surround search **Notes** patterns with more than one word or metacharacter. $—The Dollar Persona: This metacharacter is used to find and extract lines or records that have a specified pattern at the end. For example, if you want to search and extract all lines or records that end with the word Murthy, the search pattern will be ‘Murthy$’. Knowing how to extract a line or a record with a specified word at the start and finish makes it simple to extract lines with only the desired word or phrase. If the user wants to find and extract all lines that contain only Murthy for example, the search pattern will be ‘^Murthy$’. It’s worth noting that the search pattern ‘^$’ returns all blank or empty lines—lines that contain no characters. .—The Character of the Dot Except for a newline character, the dot is used to match any single character. For example, if the user wants to extract all lines or records with the name Murthy or Murthi spelled either way, the search pattern will be ‘Murth.’ Of course, names like murtha, murthb, and so on will be picked up by this pattern. Despite the fact that names like murtha and murthb are not spelled this way, murth. is one of the options in this situation. If necessary, the character class can be used to avoid any potential problems with the. (dot) matching with characters other than y and i. *—The Asterisk Symbol Multiple characters are represented with an asterisk. This metacharacter denotes the presence of one or more instances of the preceding character. For example, if you want to find all the lines that include the pattern constructed with the letter M followed by zero or more other characters, the regular expression, or search pattern, is ‘M.*’. The shell’s use of asterisk has already been explored. The metacharacter * (asterisk) matches with zero or more characters at that location in the shell. It’s important to observe the difference in behaviour between this metacharcter and the shell, as well as regular expressions used as search patterns with the grep family of programmes. Binding the search patterns using quote marks is one of the approaches used to signify regular expressions. Shell metacharacters are characters that have specific meaning for the shell and are not letters or numerals. They can’t be used in filenames because of their specific purpose. Shell metacharacters, like wildcards, can be used to indicate multiple files in several directories in a single command line. Knowing how to use them in commands will save users a lot of time in the future. When these characters are used in commands, no space is necessary before or after them. Using spaces before and after a shell metacharacter, on the other hand, will be obvious. Some shell metacharacters and their functions are listed in the table below. 

Amity Directorate of Distance & Online Education 

|214<br>||**Unix**<br>|**Operating System and Shell Programming**<br>|
|---|---|---|---|
|**Nt**<br>|<br>Metacharacte|<br>r Function|<br>Practical example|
|**oes**<br>|<br>Enter|<br>To end a command line and<br>start a new line|<br>|
||<br>Space/ Tab|<br> <br>To separate elements on a com- <br>mand line|<br> $ ls $HOME|
||<br>#|<br> <br>To start a comment in a shell <br>it|i<br> # This is a C shell script|
||<br>$ 28<br>“”<br>11|<br>scrp<br>To end line<br>To substitute a shell variable<br>To put a running command in <br>background<br>To separate commands in se- <br>quentially execution<br>To quote multiple characters<br>To allow substituting a shell <br>variable<br>To quote multiple characters<br>To substitute a command|y Onl<br>$ ls $HOME<br> $ sort longfile > longfile.sorted<br>&<br> $ (echo "Welcome!"; pwd); date<br>$grep -v “David” freshman<br> $ ls “$dirct1”<br>'2008-8-21'<br>cmd1='ls -al'|
||<br>Metacharacte|<br>r Function|<br>Practical example|
|||s<br>To begin a line<br>To negate the following charac-<br>|<br>$ ls ∼/work/file[^6]|
||ity<br>()<br>{}<br>[]<br>*<br>?<br><<br>>|Univer<br>ters<br>To execute a command list in a <br>subshell<br>To execute a command list in <br>the current shell<br>To surround a choice or a range <br>of digits or letters<br>To stand for any number of <br>characters in a filename<br>To stand for a single character<br>Input redirection operator<br>Output redirection operator<br>To connect the output of one <br>command to the input of an-<br>other command<br>The root directory<br>The separator symbol in a<br>pathname<br>To escape a single character<br>To escape Enter character to al- <br>low continuation of a shell com-<br>mand on the next line|<br> $ (echo “Welcome!"; pwd); date<br> $ {echo"Welcome!"; pwd}<br> $ ls -i [a-zA-Z]?[1-7].html<br> $ more ∼/[^0-9]*.[c,C]<br>$ ls -i [a-zA-Z]?[1-7].html<br>$ cat < gfreshman<br>$ date > td-time<br> $ ls -la | grep "wang"<br>/usr/bin<br>$ find. \(-name file1 -o -name<br> ‘*.c' \) -print > myfilepn &|
|Amity Directorate of<br>(c) A|Distance & Online Education<br>**4.3 Shell Scr**<br>A shell scrip<br>command-line in<br>referred to as scr<br>file manipulation,<br>up the environm<br>logging.<br>Batch files (<br>scripts (Windows<br>m|**ipting**<br>t is a computer programme that<br>terpreter. [1] Shell scripts come<br>ipting languages. Shell scripts can<br>programme execution, and text o<br>ent, runs the programme, and p<br>MSDos-Win95 stream, OS/2), com<br>NT stream and third-party derivat<br>|runs on the Unix shell, which is a<br>in a variety of dialects, which are<br>execute a variety of tasks, including<br>utput. A wrapper is a script that sets<br>erforms any necessary cleaning or<br>mand procedures (VMS), and shell<br>ives like 4NT—article is at cmd.exe)<br>|



**Unix Operating System and Shell Programming** 

215 

are all terms used to describe the automated mode of running an operating system **Notes** shell; each operating system uses a different name for these functions, and mainframe operating systems are associated with a number of terms. **4.3.1 Test Command: Numerical Test, File Test and String Test** The test command is included in the Bourne shell since the if statement was meant to function with commands, and many scripts require value comparison. The test command serves as a one-stop shop for testing files, values, and just about anything else. Test can compare data, check for file permissions, and even check for the existence of files, depending on the command-line variables you supply. The test command is usually implemented as a built-in command by the shell. However, test is also available as a disc application, usually in /usr/bin. You must figure out the required command-line options for the test command to build up an expression to test in order to govern what kind of test is conducted. The command-line arguments are used by the test command to determine which comparisons to make. The test command then exits with a 0 if the expression tested was true and a nonzero value (1) if it was false. If test encounters an error, it returns a value that is larger than one. You use the command-line options to specify how to compare values when creating a test. Consider the following scenario: test $x –x –eq $y Using the -eq command-line option, this example checks whether the values of x and y are equal. It’s presumed that this is a numeric equality check. If necessary, the shell will attempt to convert strings to integers. **Numerical Test** The numeric test possibilities are listed in the table below. Obviously, the variables x and y should have a numerical value. Test Usage $x -eq $y Returns true if x equals y $x -ne $y Returns true if x does not equal y $x -gt $y Returns true if x is greater than y $x -ge $y Returns true if x is greater than or equal to y Test Usage $-$y Returns true if x is less than y $x -le $y Returns true if x is less than or equal to y Passing no test-to-test results in a false value. **Example:** 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

|216<br>**Notes**<br>|**Unix Operating System and Shell Programming**<br>University Online<br>Number test.<br>echo "**** Numeric comparisons."<br>x=5<br>y=10<br>echo -n "test -eq: "<br>if (test $x -eq $y) then<br>echo "X = Y."<br>else<br>echo "X != Y. Expected."<br>fi<br>echo -n "test -eq: "<br>if (test $x -eq $x) then<br>echo "X = X. Expected."<br>else<br>echo "X != X. "<br>fi<br>echo -n "test -eq: "<br>if (test $x -eq 5) then<br>echo "X = 5. Expected."<br>else<br>echo "X != 5. "<br>fi<br>echo -n "test -eq: "<br>if (test $x -eq "5") then<br>echo "X = \"5\". Expected."<br>else<br>echo "X != \"5\". "<br>fi<br>echo -n "test -ne: "<br>if (test $x -ne 5)then<br>echo "X != 5. "|
|---|---|
|Amity Directorate of Distan<br>(c) A|ce & Online Education<br>mity<br>else<br>echo "X = 5. Expected."<br>fi<br>echo -n "test -ne: "<br>if (test $x -ne $y) then<br>echo "X != Y. Expected."<br>else<br>echo "X = Y."<br>fi<br># Note extra ! for "not".<br>echo -n "test -ne: "<br>if (test ! $x -eq $y) then<br>echo "X != Y. Expected."<br>else<br>echo "X = Y."<br>fi|



**Unix Operating System and Shell Programming** 

217 

echo -n "test -lt: " **Notes** if (test $x -lt 5) then echo "X < 5. " else echo "X = 5. Expected." fi echo -n "test -le: " if (test $x -le 5) then echo "X <= 5. Expected." else echo "X = 5." fi You should get the following output after running this script: $ sh test_num **** Numeric comparisons. test -eq: X != Y. Expected. test -eq: X = X. Expected. test -eq: X = 5. Expected. test -eq: X = "5". Expected. test -ne: X = 5. Expected. test -ne: X != Y. Expected. test -ne: X != Y. Expected. test -1t: X = 5. Expected. test -le: X <= 5. Expected. The test num script has a large number of if statements that demonstrate various numeric comparisons. The tests compare x, set to 5 and y, set to 10. Prior to each if statement, the script uses the echo command to produce a message. By printing the test on the same line as the result, it should be easier to recognise the test. The test’s predicted outcome, true or false, is also shown in the script. Consider the following scenario: echo -n "test -le: if (test $x -le 5) then echo "X <= 5. Expected." else echo "X = 5." fi Because x has been assigned the value 5, the variable x is actually less than or equal to 5. The word Expected appears in the echo statement that outputs the expected result, making it very clear which result you should get when you run this script. The echo statements also provide a shorthand to show the comparison, such as X = 5 for X equals 5, X!= Y for X does not equal Y, and X= 5 for X is less than or equal to 5. For the sake of brevity, this abbreviated text does not employ shell syntax in the output. **String Test** Text strings can also be compared using the test command. The test command compares text strings one by one, character by character. For the comparison to be valid, the characters must be same. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

218 

For some reason, text has been called strings or text strings in just about every pro- **Notes** gramming language. The usage comes from the idea of a text string as a string of characters (ofeten of bytes), one after another. The analogy doesn’t really hold up, but the terminology has. You can compare text string values or determine whether or not a string is empty. The text string test choices are listed in the table below. Test Usage "$s1" = "$s2" Returns true if s1 equals s2 "$s1" != "$s2" Returns true if s1 does not equal s2 $s1 Returns true if s1 is not null Test Usage $s1 -z Returns true if the length of s1 (the number of characters in s1) is zero $s1 -n Returns true if the length of s1 (the number of characters in s1) is not zero **Example:** #!/bin/sh a=”abc” b=”efg” if [ $a = $b ] then echo “$a = $b : a is equal to b” else echo “$a = $b: a is not equal to b” fi if [ $a != $b ] then echo “$a != $b : a is not equal to b” else echo “$a != $b: a is equal to b” fi if [ -z $a ] Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

219 

then **Notes** echo “-z $a : string length is zero” else echo “-z $a : string length is not zero” fi if [ -n $a ] then echo “-n $a : string length is not zero” else echo “-n $a : string length is zero” fi if [ $a ] then echo “$a : string is not empty” else echo “$a : string is empty” fi Output: abc = efg: a is not equal to b abc != efg : a is not equal to b -z abc : string length is not zero -n abc : string length is not zero abc : string is not empty The test strings script, like the previous one, comprises a number of if statements, each of which performs a different type of test. This test makes use of two variables: string, which is set to the beginning of a poem, and notset, which is not set and hence has no value. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

220 

Examine the tests to ensure you grasp the information, like in the prior example. Some of the examinations are challenging. The following for example, differs just by a space: if (test "$string" = "$string ") then echo "Strings are equal. else echo "Strings are not equal. Expected" fi When comparing text strings, each space might be crucial. It’s also worth noting that empty strings have no length: if (test -z $notset) then echo "Length of \$notset is zero. Expected." else echo "Length of \$notset is NOT zero." fi **File Test** You can test files with the test command in addition to the numeric and string tests. In fact, most scripts utilise the test command primarily to test files. The file options for the test commands are listed in the table below. Test Usage -d file name Returns true if the file name exists and is a directory -e file name Returns true if the file name exists -f file name Returns true if the file name exists and is a regular file -r file name Returns true if the file name exists and you have read permissions -s file name Returns true if the file name exists and is not empty (has a size greater than zero) -w file name Returns true if the file name exists and you have write permissions -x file name Returns true if the file name exists and you have execute permissions **Example:** # Locks down file permissions. for filename in * do # Initialize all permissions. 

# **Notes** 

do 

|<br># Initialize all permissions.<br>r=""<br>W=""<br>x=""|
|---|



|<br># Check to preserve existing permissions.|
|---|



Amity Directorate of Distance & Online Education 

221 

**Unix Operating System and Shell Programming** 

|Unless there is a problem, there is no output when you run this script with the<br>following command:<br>$ sh lockdown<br>The lockdown script’s outer for loop loops through all of the files in the current<br>directory. The script utilises the test command (with the [shorthand syntax) to determine<br>which permissions are currently accessible for each file. The script then executes the<br>chmod command in long letter format. The chmod command’s options remove the<br>group’s and other users’ permissions. The options also keep any permissions that the<br>user had previously.<br>niversity O<br>if [ -r $filename ]<br>then<br>r="r"<br>fi<br>if [ -w $filename ]<br>then<br>W="w"<br>fi<br>if [ -x $filename ]<br>then<br>x= "x"<br>fi<br># Lock down the file permissions.<br>chmod u+$r$w$x,g-rwx,o-rwx $filename<br>done|**Notes**<br>nline|
|---|---|
|**4.3.2 for Loop**<br>For each value in the supplied set, loops are used to execute a command or a set<br>of commands.<br>**Syntax**<br>In this syntax, the variable will be assigned one of the list_of_values, and the<br>commands between do and done will be executed on that variable. This is repeated<br>for each value supplied to the variables until all commands between do and done have<br>been executed.<br>**Examples**<br>(a) The script below prints the number sequence from 1 to 5.<br>(c) Amity U<br>dispsequence<br>#!/bin/bash<br>for x in 1 2 3 4 5<br>op<br>echo "The value of x is $x"<br>done||



Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

222 

Output The value of x is 1 The value of x is 2 The value of x is 3 The value of x is 4 The value of x is 5 As can be seen in this output, the variable x is first given a value of 1, after which the body of the loop, i.e., the echo command, is run. Following that, the variable x will be given a new value of 2, and the body will be run. This is done until the loop is completed for each variable’s value. (b) The script below prints all filenames that start with the letter b in the current directory. filescurdirectory #!/bin/bash for k in b* op echo "File name is $k" done $./filescurdirectory Variable k will be assigned a file (if one exists) from the hard disc with the initial character b, followed by any number of characters or numerals in the aforementioned script. One by one, the filenames will be set to variable k. **Output** File name is b.lst File name is bank.lst (c) The following script outputs one word per line from the file’s contents. As a command line argument, the filename will be supplied. fileoneword #!/bin/bash for k in cat $1 

# **Notes** 

#!/bin/bash for k in cat $1 dos echo $k done Output $ cat xyz.txt Ths is a test file $ ./fileoneword xyz.txt Ths is a test file 

dos done 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

223 

**4.3.3 while and until Loop Notes while** While loops are used to repeat a group of statements for as long as a logical expression is true. Syntax while [ logical expression ] op done **Examples** (a)  The script below displays the number sequence from 1 to 10. #!/bin/bash n=1 while [$n –1e 10] do echo $n (( n++ )) done **Removing extra spaces** Using the echo command, extra spaces can be readily deleted. If the echo’s argument is quoted, it is printed with tabs or multiple spaces between the arguments. The excess spaces are automatically deleted from the arguments if the parameter is used without quotes in the echo command. (b) The script below removes any excess spaces from the file’s lines and shows them on the screen. The filename is specified on the command line. removeextra #!/bin/bash cat $1 | while read k op echo $k done Output $ cat school.txt 101 Anil 75 102 Chirag 82 103 Kanika 70 104 Naman 88 105 Suman 68 106 John 88 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

|224<br>**Notes**<br>Amity Directorate of<br>(c) A|**Unix Operating System and Shell Programming**<br>Distance & Online Education<br>Through the while loop, the lines of the file school.tst will be assigned to the<br>variable k one by one, and then echoed on the screen.<br>**until**<br>The till loop is used to repeat a collection of statements until the logical expression<br>specified is false. The control will exit the loop as soon as the logical expression<br>becomes true.<br>**Example**<br>mity University Online<br>$ ./removeextra school.txt<br>101 Anil<br>75<br>102 Chirag 82<br>103 Kanika 70<br>104<br>Naman<br>88<br>105 Suman<br>68<br>106 John<br>88<br>Syntax<br>until logical expression<br>op<br>done<br>storeseqinfile<br>#!/bin/bash<br>n=1<br>until test $n -gt 10<br>op<br>echo $n >> d.bat<br>((n=n+1))<br>done<br>Output<br>$ ./storeseqinfile<br>$ cat d.bat<br>1<br>2<br>3<br>4<br>5<br>6<br>7<br>8<br>9<br>10|
|---|---|



**Unix Operating System and Shell Programming** 

225 

In the file d.bat, the following script saves the series of numbers from 1 to 100. **Notes** Note: The redirection symbol>>is used for appending the contents in the file (without affecting the earlier data). The redirection sysmbol>creates the new file (the previous data, if any, will be erased). **4.3.4 case and switch** In shell scripts, the switch case statement is a more efficient alternative to the previously learnt if-elif-else statement. The idea behind switch case statements is that we give the statement several cases (conditions) that, when met, would execute specific sets of commands. The multi-way decision-making facility is provided by this command. Essentially, it is based on pattern matching. To put it another way, it only works with string tests. The case statement’s general format is shown below. case string-value in pattern1) command command command;; pattern2) command command command;; patternN) command command command;; esac Every block of commands connected with a pattern must be terminated by double semi-colon characters, that is, ;;, as seen in the general format above. The keyword esac, which is the inverse of case, is used at the end of the case statement. When the shell encounters a case construct, the control flow will behave as follows. Each pattern is compared to the string value that follows immediately after the keyword case. When a match is detected, any commands that follow that pattern are executed until the next double semicolon characters (;;), at which point the control moves beyond the esac (that is, all other remaining patterns will be skipped and the control goes out of the scope of the case). As previously stated, this command is based on pattern matching. As a result, wildcard characters like *,?, and others can be used to create case patterns. Within the scope of a case statement, a default pattern with simply a * character can be used as the last pattern, as seen below. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

226 

# **Notes** 

###### 



<!-- Start of picture text -->
1. ls -1;;<br>2. date ;;<br>3. ps ;;<br>4. who ;;<br>5. pwd ;;<br>6. exit;;<br>*) echo "Invalid Choice"<br>exit ;;<br>esac<br>$<br><!-- End of picture text -->

casestring-value in pattern1) command command command;; pattern2) command command command;; ettee aee e o ne  a esac It is clear from the above description that the case construct acts similarly to the switch construct in c. **A Simple Menu Script** A sample script called menu.sh is provided below that accepts values from 1 to 6 and displays (a) a list of files in the current working directory if option 1 is selected. (b) the current date if option 2 is selected, (c) the process status if option 3 is selected, (d) all current system users if option 4 is selected, and (e) displays the current working directory if option 5 is selected. If the choice is 6, (f) exits, and if the choice is anything else, (g) displays an invalid option message and exits. $cat menu.sh # A shell script illustrating the use of the case construct. echo " MENU\n 1. List of files\n2. Today's Date\n3. Process status\n4.Users of the System\n5. Display the present working directory and \n 6. Quit to Unix\nEnter your option : \c" read choice case "$choice" in 1. ls -1;; 2. date ;; 3. ps ;; 4. who ;; 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 



<!-- Start of picture text -->
227<br><!-- End of picture text -->

Note: It may be observed that certain characters such as \e,\n have been jused in the **Notes** above program. TGhese sequences of characters have been used not to have a carriage return as well as to have a new line respectively. However, these do not behave as expected under linux. In Linux all the excape characters will be effective only when used with the -e option and the white space characters will be effective when used with the -n option. **Summary** ● The shell offers programming capabilities in addition to being an interface between users and the kernel and command processor. To put it another way, a shell can be thought of as a programming language. Variables are defined and used using a shell in the same way they are in any other language. The rules for creating variable names are fairly similar to those for creating filenames. ● During the boot procedure or immediately after logging in, system variables are set. The values of these variables have complete control over the working environment in which a user works. Environmental variables are another name for these factors. ● Local variables in the shell are variables that are unique to a single user’s shell and that no other Unix process understands or needs to know about. These variables are also known as user-defined variables because they are defined and utilised by specific users. During the execution of a shell script, these variables are only present for a short period. ● A programme accepts standard input from any source (the keyboard is the default source) and standard output from any source (the display screen is the default destination). It’s feasible to change both the source and the destination of a program’s input and output. Redirection changes the input source or output destination. ● Unix redirection uses the following operators: o input redirection. o output redirection. o output redirection with appending. ● A pipe is a general technique for connecting or redirecting the output of one programme as the input to another programme directly (without the use of any temporary files in between). ● Arithmetic operators such as +, -, and * are used to write arithmetical expressions, bitwise operators (<>, &) are used to operate on bits of specified integers, and logical operators (AND, OR) are used to combine logical expressions ● We must remember the following two points when utilising logical expressions containing instructions associated with the logical AND operator (&&) or the logical OR operator (||): ● If the two commands are linked by the logical AND operator, the shell will only run the second command if the first command returns a true value. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

228 



<!-- Start of picture text -->
Amity Directorate of Distance & Online Education<br><!-- End of picture text -->

● If the two commands are linked by the logical OR operator, the shell will only run **Notes** the second command if the first one returns a false value. ● Shell metacharacters are non-letter characters that have special meaning for the shell. Because of their purpose, they can’t be used in filenames. Shell metacharacters, like wildcards, can be used to specify numerous files in various directories. Using them in commands will save users time in the future. ● The test command is included in the Bourne shell since the if statement was meant to function with commands, and many scripts require value comparison. The test command serves as a one-stop shop for testing files, values, and just about anything else. ● Test can compare data, check for file permissions, and even check for the existence of files, depending on the commandline variables you supply. The test command is usually implemented as a built-in command by the shell. However, test is also available as a disc application, usually in /usr/bin. ● Text strings can also be compared using the test command. The test command compares text strings one by one, character by character. For the comparison to be valid, the characters must be same. ● You can test files with the test command in addition to the numeric and string tests. In fact, most scripts utilise the test command primarily to test files. ● In shell scripts, the switch case statement replaces the if-elif-else sentence. This statement has numerous cases (conditions) that, when met, execute various sets of actions. This command allows for multi-way decision-making. It works by matching patterns. It only works with string tests. **Glossary** ● Redirection: Redirection is a mechanism for changing the input source and/or output destination. ● Pipes: A pipe is a general technique for connecting or redirecting the output of one programme as the input to another programme directly ● The $0 Variable: $0 is a special shell variable that stores the programme name and the parameter number 0 (zero). ● The set Command: This command assigns Values to Positional Parameters. ● echo command: Messages are shown using the echo command. It comes particularly handy when creating interactive shell programmes. It accepts zero, one, or more arguments. Arguments can be specified as a string within a pair of double quotes or as a series of individual symbols (“ “). ● Read: The read command is used to give interactive input to a shell programme (script).read command. his command only reads one line before assigning it to one or more shell variables. ● String Test: The test command compares text strings one by one, character by character. ● File Test: You can test files with the test command in addition to the numeric and string tests. 

229 

**Unix Operating System and Shell Programming** 

**Notes** 

   - while loop: While loops are used to repeat a group of statements for as long as a logical expression is true. 

   - until loop: The till loop is used to repeat a collection of statements until the logical expression specified is false. The control will exit the loop as soon as the logical expression becomes true. 

   - Switch-Case: A multiway branch statement is the switch statement. It makes it simple to route execution to different areas of code based on the expression’s value. 

- The MAIL Variable: The absolute pathname of the file containing the user’s mail is stored in this variable. 

- ● The SHELL Variable: The name of the user’s shell software is stored in this variable as an absolute pathname. 

- **Check Your Understanding** 1. _ _ _ _ _ _ _ _ _ command can be used to make the loop run the next iteration. a. while b. break c. continue d. for 

- 2. POSIX Stands for: a. Portable Operating System Interface b. Portable System Interface c. Portable Operating System Interface Xen d. None of the above 

- 3. _ _ _ _ _ _ _ __ is a statement that requires pattern matching. a. echo b. programme c. Case d. none of the above 

- 4. Using the _ _ _ _ __ operator, the input source is redirected (to something other than the default, which is the keyboard) a. (less than) b. greater than c. equal to d. twice greater than 

- 5. The _ _ _ _ _ _ _ _ _ operators are used to redirect the output destination a. Less than b. Equal to 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

230 

c. greater than **Notes** d. None of the above 6. A_ _ _ _ _ is a general technique for connecting or redirecting the output of one programme as the input to another programme directly (without the use of any temporary files in between). a. Pipe b. input redirection c. Standard input d. output redirection 7. The_ _ _ _ __ operators are mostly used for object comparison. a. Conditional b. Relational c. Arithmetic d. Logical 8. The _ __ _ _command is used to give interactive input to a shell programme (script). a. read b. Echo c. Case d. None of the above 9. The _ _ _ _ _ _command is usually implemented as a built-in command by the shell. a. test b. echo c. chmod d. exit 10. _ _ _ _ _ _loops are used to repeat a group of statements for as long as a logical expression is true. a. if b. for c. While d. If else 11. The_ _ _ _ _ _ loop is used to repeat a collection of statements until the logical expression specified is false. a. For b. While c. If d. Till Amity Directorate of Distance & Online Education 

231 

**Unix Operating System and Shell Programming** 

12. In the_ _ _ _ _ _ _ statements we can give several conditions at a time to execute specific sets of command. 

   - a. While 

   - b. do while 

   - c. Switch case 

   - d. If else 

#### **Exercise** 

1. Define Shell as an Interpreter. 

2. What do you mean by shell variables? 

**Notes** 

3. Define environment variables and keywords. 4. Define Shell Script and its execution methods. 5. Define the term Redirection and Pipes. 6. What do you mean by pattern matching and command substitution? 7. What do you mean by setting positional parameters (set command)? 8. Define following items: i. Assignment Statements ii. Arithmetic Operator iii. Logical Operator iv. Relational Operators v. Read vi. Echo 9. Define the terms Shift and Meta characters. 10. Explain the following terms test commands: i. Numerical Test ii. File Test iii. String Test **Learning Activities** 1. Create a shell program using while loop. 2. Create a shell program using for loop. 3. Create a shell program using a case and switch statement. **Check Your Understanding - Answers** 1. c 2. a 3. c 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

232 

4. a **Notes** 5. c 6. a 7. b 8. a 9. a 10. c 11. d 12. c **Further Readings and Bibliography:** 1. Introduction to Unix and Shell Programming, by M. G. Venkateshmurthy 2. The Linux Command Line: A Complete Introduction, by William E. Shotts Jr. and William E. Shotts, Jr. 3. Linux Command Line and Shell Scripting Bible, by Christine Bresnahan and Richard BLUM 4. Classic Shell Scripting: Hidden Commands that Unlock the Power of Unix, by Arnold Robbins and Nelson H. F. Beebe 5. Unix Power Tools, Tim O’Reilly 6. Mastering Linux Shell Scripting: A Practical Guide to Linux Command-line, Bash Scripting, and Shell Programming, 2nd Edition, Andrew Mallett and Mokhtar Ebrahim 7. Classic Shell Scripting: Hidden Commands that Unlock the Power of Unix, Arnold Robbins and Nelson H. F. Beebe 8. The Linux Command Line, 2nd Edition: A Complete Introduction, William Shotts 9. A Practical Guide to Linux Commands, Editors, and Shell Programming, Mark G. Sobell 10. Learning the bash Shell, Book by Cameron Newham 11. Linux Command Line and Shell Scripting Bible, Christine Bresnahan and Richard BLUM 12. How Linux Works: What Every Superuser Should Know, by Brian Ward 13. UNIX: The Complete Reference, Second Edition, Rachel Klee, Douglas A. Host, Richard R. Rosinski, Kenneth H. Rosen Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

233 

**Module - V: System Administration Notes Learning Objectives: At the end of this module, you will be able to understand:** ● Adding and Removing Users, Changing Password ● Disk Management, Starting and Shutting Down the System ● File System Mounting and Unmounting ● Monitoring System Usage ● Ensuring System Security **Introduction** A superuser on a Unix system is a user who has full access to all files and commands. The superuser’s account has the username root. Many administrative operations and commands necessitate superuser privileges. You can become a superuser in one of two methods. The first option is to log in as root to the console. The second method is to use su after logging in with a different username, as demonstrated below. $/bin/su – password: #not echoed > # The system requests for the superuser’s password when the su command is submitted. If the user enters the proper password, the system displays a pound sign (#), indicating that the user has successfully become the superuser. The su command line’s dash character (-) switches the shell environment to that of the superuser. To put it another way, the home directory is changed to / (the root), and the PATH variable is reset to include the directories containing administrative commands. The exit command or the keys can be used to return to the original user’s account. Even if a user knows the superuser’s password, it is recommended that they only employ superuser status when absolutely necessary. This is due to the fact that, unlike many other operating systems, a Unix superuser has complete access to all files and commands at all times. A single blunder or lapse of judgement on his or her behalf might bring the system down. In fact, if one knows the passwords of the other users, one can use the su command to become any user (not necessarily the superuser). As a result, the su command is better known as the substitute user command rather than the superuser command. The successful management of a system is primarily the responsibility of a system administrator. A system administrator’s responsibilities are listed below in a succinct list. Starting and shutting down the system. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

234 

● User management: Adding, updating, and removing users is the responsibility **Notes** of the system administrator. Users’ accounts are created or deleted at this point, passwords are granted or revoked, and a basic working environment is provided via the system-wide profile file, among other things. ● Disk space management: The system administrator monitors how much memory a certain user is using or requires on a regular basis and decides whether to limit memory consumption or reallocate memory space by compressing crucial but infrequently used files for example. For this, commands like du, df, compress and uncompress, and others are utilised. ● Taking backups and restoring files: Backups of all critical files are taken at regular intervals, depending on the relevance of the data. Occasionally, a full backup of the file system is taken. This can be done manually or with the use of special cornrelated instructions and scripts. Cpio, tar, and dump are some of the commands used for taking backups and restoring necessary files or entire file systems. ● Responsible for the installation of the software: The system administrator is in charge of installing new software, as well as updating existing software in the event of a system failure. ● Responsible for all the local events: The system administrator is in charge of keeping all users informed about their and the system’s activity. The system administrator wields enormous authority. There are a number of commands that are only available to him. Also, when used by the system administrator, several commands function differently. In the following paragraphs, we’ll go through some of the privileges a system administrator has and some of the commands that behave differently when used by him. One of the most significant capabilities that a system administrator has is the ability to change the properties of any file regardless of its permissions. Another crucial permission that an administrator has is the ability to use the rm command to remove a file as well as start or stop any process. In other words, the ownership limitation on a file or a process does not apply to him. Even if the system administrator does not know the old password, the passwd command can be used to provide a new password to any user. As a result, a system administrator can change anyone’s password without knowing it. Naturally, if a user forgets his or her password, there is no way to recover it. However, even if the superuser is unaware of the original password, he or she can assign a new one. Another power a system administrator has is the ability to use the date command to reset the system time. To set the time, use the date command with an eight-character numeric parameter that indicates the month, day of the month, and time in the format MMDDHHmm, as shown below. The command behaves differently in the hands of a system administrator in this situation. #date 12031934 A system administrator also has the ability to communicate with all users, regardless of whether or not the terminals have write access. He can for example, use the wall command to send an emergency message to all currently logged-in users. A system administrator can also set a limit on the maximum file size that a user is allowed 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

235 

to create (using the ulimit command). He can also grant or prohibit particular users **Notes** access to commands like at, batch, and corn. A system administrator can limit a user’s activity by giving a limited shell (rsh) or by permitting the user to run just a specified script by adding a relevant entry to the.profile file. **5.1 System Administration** The regular operation of a system is directly dependent on how well the system’s resources are used and how the varied activities of the various users are monitored and controlled. The system administrator is in charge of the system’s overall health as well as its use. This chapter begins by defining the privileges and responsibilities of a system administrator. There’s also a quick look at system security, disc space management, backup and restore, the implementer’s perspective on file systems, and mounting and unmounting file systems. Because Unix is a multiuser system, multiple users will be using it at the same time, completing different types of tasks. Users and their activities must be effectively regulated or administered from the standpoint of security and system functionality. A system administrator is in charge of this task. A system administrator’s obligations (duties) and privileges are numerous. As a result, a superuser is often known as a system administrator. **5.1.1 Adding and Removing Users, Changing Password** To create a new user account, we use the useradd command. We can specify the home directory, group name, shell, and username when creating a new user account. Syntax useradd -d homedirectory -g groupname -s shell userid The following are the terms that make up the syntax: -d homedirectory It refers to the home directory for the new account. -g groupname It refers to the group name or ID (GID) to which the new user will belong. -s shell It refers to the default shell for the new account. userid It refers to the unique user ID (UID) of the new user. **Examples** # useradd -d /home/john -g it -s /bin/sh johny123 This command creates by user ID johny123 who is a member of the group it. The user’s home directory is named /home/john. By default, the user will utiliseBourne shell. Each user ID should be distinct. If we try to create a user using an already-existing user ID, we will receive an error message stating that the user already exists. Note: The group name should already exist before its use in the earlier command. # useradd -u 200 -g bank -c “Microchip” -d /home/mce -s /bin/ksh -m mce 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

236 

This command creates the user mce and the group bank with a UID of 200. The **Notes** user’s home directory is /home/mce, and the Korn shell will be used. The -m option guarantees that the user’s home directory is created if it does not already exist, as well as transfers a sample,.profile, and.kshrc to it. In the /etc/passwd file, it additionally adds the following line: mce:x:200:100:Microchip:/home/mce:/bin/ksh The username is the first field mce. The password encryption is no longer stored in the second field(x). The UID and ID are stored in the third (200) and fourth (100) fields, respectively. The fifth field (Microchip) is used to record the user’s information, such as name and address. The home directory (/home/mce) is shown in the sixth field, and the shell (/bin/ksh) is determined in the last field. The new user’s password must be set. The command passwd mce makes this simple. The user mce account is now ready for use. Except for password encryption, all user information is now saved in /etc/passwd. /etc/shadow stores the encryption, i.e. the encrypted password. Passwd uses this control file to verify the user’s password’s authenticity. Note: The last field in /etc/passwd is actually the command that has to be executed when a user logs in **Remove User:** To delete/remove an existing user account, we use the userdel command: Syntax userdel [-r] userid The -r option is used to delete a user’s home directory in this case. **Example** To remove the userid, johny777, we will give the following command. $ userdel -r johny777 Here, the -r option is used to remove the user’s home directory as well **Changing password:** It is recommended that login passwords be changed at regular intervals to avoid the potential of unwanted access to files. The command for changing the password is passwd. Syntax $passwd We will be requested to provide the old password before supplying the new password when we run the passwd command (to confirm that only authorised people are changing the password). Furthermore, the new password should be very distinct from the old one. It should have at least six characters, two alphabets, one numeric character, and one special character. We might get the output given in the following example after running the command. 

Amity Directorate of Distance & Online Education 

237 

**Unix Operating System and Shell Programming** 

**Notes** 

|**Example:**<br>|
|---|



|$passwd<br>|
|---|



Changing password for Amit Old password: ********* New password: ********** Re-enter new password: ********** We may obtain the following error if the new password and the old password are not substantially distinct from each other: 

At least three locations must be different between passwords. 

If the two passwords supplied in New password and Re-enter new password are not the same, the following error will occur: They don’t match Try again If the two passwords entered in New password and Re-enter new password are identical, the user’s password will be changed, and we will receive the following confirmation message: Password updated successfully. **5.1.2 Disk Management, Starting and Shutting Down the System** There will always be a need for extra disc space, no matter how much one possesses. One can attribute such a need to a variety of factors, including the ones listed below. Many files that are neither important nor used may just be present and need to be erased or saved as backups. A file system’s or a user’s allowed space may be underutilised, and someone else may require greater space. In this case, the space must be re-appropriated. The space is available, but owing to the lack of inodes, it is not feasible to create new files. New users are being added. New applications that use a lot of space, and so on. It is vital to know how much space is available or how much space is actually being used before the space is re-appropriated. Unix programmes such as df and du can be used to find out how much free space is available and how much space is being used. The next paragraphs provide a quick overview of these commands. **The df Command** The df (disc free) programme is used to determine how much disc space a file system has available. If no file system is supplied, this command displays the total 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

238 

amount of free space on all file systems. The free space available on all file systems is **Notes** displayed in the example below. sdf / (/dev/dsk/c0d0s2), 14534 blocks 2965 inodes /usr (/dev/dsk/c0d0s2) 203028 blocks 51007 i nodes $ This system has two file systems, as shown in the output above. It informs you of the number of free blocks and inodes available. Each block is typically 512 bytes long. On other systems, however, the block size may be 1024 bytes. As illustrated in the following example, using the –t option returns information about the total amount of blocks and inodes in each file system. $ $t (/dev/dsk/c0d0s0), 14534 blocks 2965 inodes total: 31552 blocks 3940 inodes /usr (/dev/dsk/c0d0s2), 203028 blocks 51007 inodes total: 548126 blocks 64542 inodes **The du Command** The du (disk usage) programme is used to determine how much disc space each subdirectory and file in a current directory have consumed. This command generates reports in terms of the blocks used by default. When the du command is used with the current working directory set to /usr/mgv, the following report will appear. $du 4 ,/notice 12 ,/src 20 , $ In the preceding report, the dot (.) character denotes the current or current working directory. The data also reveals that./notice takes up 4 blocks,./src takes up 12 blocks, and the dot (.) takes up 20 blocks. This command provides a large number of options to choose from. The –a (all), –b (bytes), and –s (summary) options are the most common. The use of the options is demonstrated in the examples below. $du -a 4 ./notice ./src/basic 4 ./src/oracle 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 



<!-- Start of picture text -->
239<br><!-- End of picture text -->

12 ./src **Notes** 20 $ q- np$ 4096 ./notice 12288 ./src 20480 $ s- np$ 20 $ One can see from the examples above that ● The –a option shows the total size of all the directories in blocks, as well as the space used by each of the files within the directory. ● The –b option shows the space used by each file in bytes, and ● the –s option just shows the total size of all the directories in blocks. **File Compression** Compressing files can be done with a variety of commands. Compressing files is one of the ways to save space on your hard drive. Compressed files can be sent over vast distances for little money. One or more compression utilities are included with every Unix system. The compressed files can also be decompressed using commands. Pack is one of the first compression instructions. Its decompression counterpart is unpack. These commands, however, are rarely used nowadays due to their inefficiency. Compress for compressing files and uncompress for decompressing compressed files are two commands that are commonly used with Unix. The file sample is compressed using the command line described below. $ compress sample $ The extension.z will be applied to the names of all files compressed with this command. As a result, sample.z is the compressed version of sample. The uncompress command can be used to uncompress the compressed file sample.z, as illustrated in the example below. $ uncompresssample.z $ The extension.z will be applied to the names of all files compressed with this command. As a result, sample.z is the compressed version of sample. The uncompress command can be used to uncompress the compressed file sample.z, as illustrated in the example below. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** $ gzipsales.dbf $ The command line above creates a compressed file named sales.dbf.gz. Also available in Linux is the DOS compression programme zip. This command’s main benefit is that it merges numerous files into a single file. The zcat command can be used to inspect compressed files created with the compress or gzip commands. For.z and.gz files, zcat is the counterpart of cat. When this command is performed, it uncompresses the compressed file, shows its contents, and then compresses it again. In other words, the compressed file visible on the screen is still compressed on the hard disc. The following two facts can be deduced from the discussion in this section. ● The du and df commands provide information about the amount of memory space available and used. ● With compression commands, memory space is actually saved directly on the storage location. Disk space management can be defined as the process of reducing storage space by using any technology. There are several sophisticated utilities in Unix that may be used to move files in and out of a system. **Starting and Shutting Down the System** Bootstrapping is the process of starting a computer. The computer does a selftest and loads a boot programme from the boot device into memory during the bootstrapping phase. The boot software instals the kernel and provides control to it, which then configures the devices, verifies hardware status, identifies new hardware, initialises existing devices, and starts the system processes. The kernel locates the root, swaps and dumps devices, and performs a variety of duties such as process scheduling, physical memory management, virtual memory management, and hardware diagnostics. After all of these basic actions have been completed, the kernel spawns a new process that will run the init software as process PID 1. Process 0 is a kernel component that acts as a scheduler for determining which processes to run next. It also does memory page swapping, which entails shifting memory pages in and out. When the system is running, the init process runs as process 1 and is constantly in the background. It switches to single-user mode, which is essentially a minimal system setup. 

240 

# **Notes** 

Bootstrapping is the process of starting a computer. The computer does a selftest and loads a boot programme from the boot device into memory during the bootstrapping phase. The boot software instals the kernel and provides control to it, which then configures the devices, verifies hardware status, identifies new hardware, initialises existing devices, and starts the system processes. The kernel locates the root, swaps and dumps devices, and performs a variety of duties such as process scheduling, physical memory management, virtual memory management, and hardware diagnostics. After all of these basic actions have been completed, the kernel spawns a new process that will run the init software as process PID 1. Process 0 is a kernel component that acts as a scheduler for determining which processes to run next. It also does memory page swapping, which entails shifting memory pages in and out. When the system is running, the init process runs as process 1 and is constantly in the background. It switches to single-user mode, which is essentially a minimal system setup. 

setup. mounted. 

#### **Single-user Mode** 

Administrative and maintenance tasks are best performed in single-user mode. In order to start single-user mode, init forks to establish a new process, which then runs the default shell, Bourne shell, as root user. A # prompt appears, indicating that we have root access and may perform administrative activities. We can change the date, verify the file systems, and so on. There are no daemons running in single-user mode, and the system is not connected to the network. Other file systems can be mounted manually as needed, with the exception of the root partition, which is automatically mounted. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 



<!-- Start of picture text -->
241<br><!-- End of picture text -->

**Multi-user Mode Notes** Init is the parent of user login shells and the progenitor of all future Unix processes. It gets the system ready for users and checks the integrity of the local file systems, starting with the root and other critical ones. init is responsible for the following tasks: ● Examining the file systems’ integrity. ● Local discs are mounted. ● Starting daemons for printing, mail, logging, and cron, among other things. ● The system initialization scripts specify and carry out certain operations, such as enabling user logins. We can say that the Unix booting procedure is complete and the machine is in multi-user mode after these activities are completed. As a result, users will be able to access the system. **Shutting Down the System** The way UNIX and Linux machines were shut down used to be quite sensitive. Modern systems are less sensitive, especially when using a strong filesystem, but it’s always a good idea to shut down the machine gracefully if possible. Improper shutdown can cause a wide range of issues, from little annoyances to catastrophic disasters. Databases that aren’t properly terminated are prone to corruption and integrity problems. Rebooting the operating system is an appropriate initial course of treatment for many problems with consumer-oriented operating systems. Because UNIX problems are more nuanced and sophisticated, restarting is only beneficial in a limited number of circumstances. You should reboot whenever you change a startup script or make significant system modifications only to make sure the system boots up successfully. You’re unlikely to remember the details of your most recent adjustments if you don’t uncover a problem for several weeks. shutdown: the genteel way to halt the system The shutdown command is the safest, most courteous, and thorough way to bring the system to a halt, reboot, or return to single-user mode. Its method is a little antiquated on desktop machines because it dates back to the days of time-sharing systems. Regrettably, nearly every vendor has chosen to meddle with the shutdown arguments. We go over the command in general, then break down the syntax and arguments for each platform. You can tell shutdown to hold off on shutting down the system for a bit. Shutdown provides notifications to logged-in users at progressively shorter intervals during the waiting period, notifying them of the imminent outage. By default, the warnings merely state that the system is being shut down and the amount of time until the event; however, you can add your own short message. Your message should explain why the system is being shut down and give an estimate of when users will be able to log in 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

242 

again (for example, “back at 11:00 a.m.”). When a shutdown is approaching, users will **Notes** not be able to log in, but they will see your message if you specified one. Most shutdown programmes let you choose whether the computer should halt, go into single-user mode, or reboot. You can sometimes indicate whether or not you wish to fsck the drives following a reboot. A thorough fsck on a contemporary system with a large disc can take a long time; you can usually bypass the tests if you shut down the system cleanly. (When filesystems are properly unmounted, most systems skip the fsck checks automatically.) On our test systems, the shutdown command-line options are listed in the table below. SystemPathname Time R H S F Linux /sbin/shutdown time -r h = fb Solaris /usr/sbin/shutdown -gsecs -i6 -iS HP-UX /etc/shutdown secs -r -h AIX /sbin/shutdown +time -r -h -m **Table: The many faces of shutdown** R = Reboot, H = Halt, S = Enter single-user mode, F = Skip fsck Red Hat and SUSE, but not Ubuntu A Linux shutdown command for example, that warns users of scheduled maintenance and shuts down the system at 9:30 a.m. would look like this: $ sudo shutdown -h 09:30 “Going down for scheduled maintenance. Expected downtime is 1 hour.” A relative shutdown time can also be specified. The following command for example, shuts down the system 15 minutes after it is run: $ sudo shutdown -h +15 “Going down for emergency disk repair.” **halt and reboot: simpler ways to shut down** The halt command performs the necessary tasks to shut down the system. Shutdown -h invokes it, however it can also be used on its own. halt logs the shutdown, kills non-essential programmes, runs the sync system call (which is similar to the sync command), waits for filesystem writes to finish, and then halts the kernel. The sync call is prevented by using pause -n. After fsck has repaired the root partition, it uses it. If fsck did not use -n, the kernel may replace fsck’s repairs with old superblock versions cached in memory. While reboot is nearly identical to halt, it causes the machine to reboot rather than halt. Shutdown -r causes a reboot. **5.1.3 File System Mounting and Unmounting** A file system is a tree-like hierarchy of directories with / (forward slash) as the root and /usr, /tmp, /etc, /bin, and other directories as its branches. Each directory has its 

Amity Directorate of Distance & Online Education 

> **Unix Operating System and Shell Programming** 243 own set of subdirectories. To access a file or file system on a storage device, it must be **Notes** mounted on the available file system, or mounted on a mount point. The mount point is normally an empty directory to which the storage device’s extra file system is mounted. The additional file system’s root directory will be the empty directory. Any device’s file system, whether it’s a partition of a hard disc drive, a CDROM, a pen drive, or something else, can be mounted on a mount point to gain access to it. When we mount a CDROM to a directory, the CDROM’s file system appears in that directory. In practise, more than one file system will reside on distinct partitions on the same disc or on multiple discs. At startup time, all of these file systems combine to form a single file system. The primary file system is then created from the root file system. Mounting is the process of attaching a file system to another file system, either automatically or manually. Unmounting is the process of removing a file system from another file system. Attaching and detaching file systems are done with the mount and umount commands, respectively. block 164 block 426 root directory /usr /usr/mgv inode 96 inode 9 directory inode 51 directory directory 2 Mode 9 Mode 51 Mode 2 … timessize 1 … timessize 9 timessize 5 bin 29 Vnn 80 notes To data 8 dev 164 42 rmk 426 92 memos 620 624 blocks 620 624 14 etc 51 mgv 84 projects 9 usr inode 9 22 anm inode 51 96 sample inode 96 the file 6 tmp shows that/usr is in looking up shows that/usr/mgv 70 darsha the contentsshows that /usr/mgv/samplewill be available looking up block 164 this directory isin looking up of the file on these data blocks this directory yields inode 51 block 426 this directory sample yields inode 9 yields inode 96 is in blocks 620 624 **Fig: Illustration of the file-accessing mechanism** Command of the mount Mounting is the process of connecting a secondary file system to a primary file system. Mounting file systems is done with the mount command. To mount a file system to the main file system, the primary file system must have an empty directory. If an empty directory isn’t present, one must be created. At this empty directory point of the parent file system, the root directory of the new file system (the file system to be attached) is attached. The mount point is the location where the attachment takes place. On the primary file system, Unix provides a default mount point named /mnt. In the root (/) directory, there is a directory called mnt. As parameters, this command requires both the device name and the mount point. As an example, as shown below, the directory /dev/fd0 is attached to the existing file system at the mount point /mnt. #mount /dev/fd0 /mnt The device name is /dev/fd0, and the mount point is /mnt in the example above. You can mount a file system to a directory on the root file system on some systems, even if the directory isn’t empty. If such an attachment is created, any files that were present at the mounting point will be inaccessible for the duration of the attachment. Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

244 

Without any parameters, the mount command displays information about file systems that have previously been mounted on the system. usr bin devlibmnt usr File system before the mount 1 bin dev lib mnt usr **Figure:Unified file system after the mount** The command umount Unmounting is the process of separating a file system from a unified file system. Unmounting is done with the umount command. This command only takes one argument. **Syntax** umount {file system to unmounted} {mount directory} {options} The following are some of the most commonly utilised options: -a It unmounts all the mounted file systems. -f It forcibly unmounts the file system. Forcibly unmounting a file system is not recommended since the data on the file system may be corrupted. Examples (a) # umount /dev/cdrom /mnt (b) # umount /dev/hda3 /framework The first example removes the CDROM drive from the /mnt mount directory. In 

# **Notes** 

The first example removes the CDROM drive from the /mnt mount directory. In the same way, the second example unmounts the hda3 hard disc partition from the / framework mount directory. We can set up our Unix system to mount storage devices automatically when they are inserted. This, however, may result in security issues and should not be used in networked systems. 

### **5.1.4 Monitoring System Usage** 

As a system administrator, you must keep track of all system activity and be knowledgeable of all aspects of your systems, including: 

- What is the normal load? 

- Who has access to the system? 

Amity Directorate of Distance & Online Education 

245 

**Unix Operating System and Shell Programming** 

**Notes** 

|●<br>When do i<br>|ndividuals access the system?<br>|
|---|---|



A key part of system management is staying on top of what’s going on with your machine. On a daily basis, the two most crucial items to keep an eye on are: 

- (1)  disk space and 

- (2)  load on the processor(s). 

When you run out of disc space, many programmes will shut down since they won’t be able to create temporary data. Allow rogue software to eat up too much processing time, and everything else suffers. 

There is never a time in the life of a UNIX administrator when a system does not need to be watched. At some point and in some way, every system that an administrator touches must be monitored. It could be for a variety of reasons, including security, performance monitoring, troubleshooting, disc usage, or hardware issues. The system must be monitored for any purpose. One of the most typical reasons is to collect system utilisation data in order to develop management reports and pretty graphs. The data gathered should also provide a solid indicator of the system’s future path. On most systems, a pattern emerges after a period of time. The requirement for additional memory, faster CPUs, and more disc space grows when programmes and other pieces of software are upgraded and the environment expands with users and other devices. In a perfect world, you could go to management and request more disc space or memory, and they would just say, “OK.” However, in the real world, every corporation adheres to a budget. If it’s not in the budget, it won’t be bought. Which is useful only when a vendor is pressuring you to buy his wares. Tell him straight up that no money has been set aside for his product. He usually doesn’t call again until the first day of the next fiscal year. Depending on the programmes or services running on them, CPUs respond in a variety of ways. A rendering system can have 18 CPUs, be 98 percent occupied all of the time, and yet be normal. Many systems with low load averages may see a gradual increase or even moments of sudden spikes. During typical business hours, load averages might substantially increase or decrease. The drops become fewer with time, and the CPUs become increasingly overworked. When you’re keeping an eye on your memory, you can notice a few things. Memory grows over time as applications are upgraded, new services are added, and user productivity rises. The system slows down as memory grows and more information is swapped out. Another scenario is that a new user utilises the system for a different purpose or that a new application is installed, necessitating the installation of new memory. Keep an eye on the disc space as time passes. It frequently performs an intriguing action. When you need extra disc space, you can notice quite quickly. Disk use fluctuates at first, but it always climbs far more than it ever reduces. Most users are unconcerned about the percentage of available disc space; they appear to believe there is an infinite quantity until it runs out. When it does run out and the drives are full, customers typically only delete 5–10% of the space because everything is important to them. When they refuse to accept other options (archiving, recordable CDs, etc.), all 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

246 

you can do is sit back and watch the consumers battle for disc space in the remaining **Notes** 10%. By this time, it’s too late, and users begin to vent their frustrations on you, demanding that you perform miracles and create more space where none exists. **Monitoring disk space** A key system-administration function is anticipating the need to add disc space before you run out. For the entire system or any directory in the file system, you may see both available and utilised space. To obtain a summary of the complete system’s disc utilisation, go to: df -[kl] [-v] [filesystem] bdf -[k] [filesystem] Depending on the flavour you’re using, the df command has several variations. The BSD form of df is used to display the available space in the examples that follow: % df -kl Filesystem            kbytes    used   avail capacity  Mounted on /dev/dsk/c0t1d0s0    1203886  896255  187251    83%    / /dev/dsk/c0t1d0s6     634354  194243  376681    34%    /usr /dev/dsk/c0t2d0s0    3941764 3420328  324351    91%    /local /dev/dsk/c0t0d0s6    3692074  591902 2730972    18%    /mnt **Monitoring at Boot Time** Throughout the boot scripts that bring the UNIX operating system up, there are many informational echo statements. If you want more information while the server is booting, you can add more echo statements to the various boot scripts, /etc/rc.boot, / etc/rc.local, and /etc/rc. From beginning to end, these files are well-documented. Simply change the comments to statements, and the console will be populated with information the next time you boot. # vi /etc/rc.local # # Trying to add a default route… # if [ ! -f /sbin/route -a -f /etc/defaultrouter ]; then route -f add default `cat /etc/defaultrouter` 1 fi This is a section in /etc/rc.local that can be changed to explain what happens next. To better understand what is happening during the boot process, change the remark to an echo statement that is displayed when the machine boots: 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

247 

# **Notes** echo “Trying to add a default route…” # if [ ! -f /sbin/route -a -f /etc/defaultrouter ]; then route -f add default `cat /etc/defaultrouter` 1 fi **Starting with a Fresh Install** Every type of monitoring requires a starting point. Start capturing snapshots of your system when it has been developed or rebuilt and is ready to go into production. If you wait until the users enter the system, you’ll never have a solid set of numbers to work with when determining whether the system is overburdened. There are no two systems that have the same set of numbers. When several systems are compared using the upload command, this can be seen. Each one yields a different number. **Platform: HP—K460, 500MB memory, 2 CPUs, multiple databases applications, 62 users** BASE:         7:35am  up 1 day,  2:52,   1 user, load average: 0.53, 0.29, 0.14 PRODUCTION:  10:17am  up 13 days,  3:06,  62 user, load average: 2.53, 2.29, 2.14 **Platform: Linux—P166, 64MB memory, 1 CPU, Web Server, 3 users** BASE:         6:40am  up 1 day, 5:12,  1 user, load average: 0.00, 0.00, 0.00 PRODUCTION:  11:04am  up 2 days, 10:09,  3 user, load average: 0.23, 0.28, 0.31 **Platform: SGI—Onxy2, 1GB memory, 16 CPUs, render server, 17 users** BASE:         7:26am  up 18:23,  1 users, load average: 0.01, 0.02, 0.02 PRODUCTION:   16:10pm  up 4 days 12:42,  17 users, load average: 4.06, 4.02, 4.03 **Platform: SCO—P150, 64MB memory, 1 CPU, database application, 5 users** BASE:         7:28am  up 1 day, 14:57,  1 users, load average: 0.03, 0.01, 0.01 PRODUCTION:   17:35pm up 2 days, 13:15,  5 users, 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** load average: 0.44, 0.32, 0.42 **Platform: Sun Sparc 20, 192MB memory, 1 CPU, Web server, 15 users** BASE:         7:27am  up 1 day(s), 14:59,  1 users, load average: 0.04, 0.05, 0.04 PRODUCTION:   15:20pm  up 4 day(s), 15:22, 15 users, load average: 1.43, 1.43, 1.62 These are values obtained from various platforms when the systems were first established, when there were no users and everything was pleasant and quiet. The systems are in full production, but not overburdened, in the second set of load averages. You can see how drastically the values differ. Because many various combinations of apps and system configurations can be put up and executed, your values will differ as well. When there are users on the system, the values increase. Keep an eye on these numbers and see how they relate to disc I/O and RAM utilisation (with vmstat and sar commands). These are the numbers you need to pay attention to and track. The uptime load average values should grow in magnitude if and when the system peaks and begins to slow down. Keep in mind that, as shown in the preceding cases, an overloaded system with a load average of 4 on one system may be underused with the same value of 4 on another system. When the system peaks and you have a baseline to compare it to, you’ll be able to tell when it’s on its way to being overloaded or underused. **Monitor with tail** Tail is one of the most effective ways to keep track of numerous system files. Syntax: tail -number file When seeing the last x number of lines in a huge file, always use tail. When you only have 24 lines to deal with on a VT100 type terminal, a nonscrolling X terminal, or a window session, it comes in useful. # tail -10 /var/adm/sulog 

248 

# **Notes** 

SU 10/07 14:03 + ttyq7 cassi-root-crv 

SU 10/07 14:20 + ttyq8 cassi-root-crv 

SU 10/10 10:26 - ttyq2 mike-root-mxk 

SU 10/10 10:27 + ttyq2 mike-root-mxk 

SU 10/11 15:28 + ttyq1 root 

SU 10/11 15:32 + ttyq1 root 

SU 10/12 20:07 - ttyq3 baday-root-bad 

Amity Directorate of Distance & Online Education 

249 

**Unix Operating System and Shell Programming** 

**Notes** 

SU 10/12 20:08 - ttyq3 baday-root-bad SU 10/12 20:08 - ttyq3 baday-root-bad # Cut the Log in Half 

It is sometimes necessary to reduce the size of log files. This is one method for halving the log file. 

Syntax: bc tail -number wc [-l] file Find the number of lines in the log file: % wc -l SYSLOG 1234567 Divide this number in half: % echo “1234567 / 2” | bc 617283 tail can give the last portion of the file in one of two ways: by counting the distance in lines down from the top of the file or up from the bottom. **Mail a Process** One of the simplest types of notice when processes or tasks are being watched is email. Syntax: [command|script] | mail [-s subject] address [command|script] | Mail [-s subject] address You can use the mail command to send the output of a command or script. The output of a command or script is written to a file by a manual or programmed procedure. Then run the mail command, which will read the file and send the contents to an email address. # tail -20 /var/adm/suslog> /tmp/sulog # mail admin@rocket.ugu.com Subject: Root Access ~r /tmp/sulog # rm /tmp/sulog 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

250 

# **Notes** 

- Fully compiled source directories—/local/src. 

- Old versions of third-party software not being used. 

#### **Watching by grepping the Difference** 

To keep track of problems that might be lurking in huge log files, use grep with diff. 

#### **Syntax:** 

grep [pattern] 

diff file1 file2 

The following command can be piped into mail to replace the entire process: # tail -20 /var/adm/sulog | mail -s “Root Access” admin@testmail.com The last 20 lines of the file, which record who signed in as superuser and mail the information to the system administrator, are the outcome. **Find the Disk Hog** When disc space is at a premium, it’s critical to rapidly identify what’s hogging the most space. Syntax: du -s [dirname|filename] sort -rn The du command can be used to get a disc usage report in many different sections of a system. This command should be used in concert with sort to get a comprehensive list of offenders in reverse numerical order. The highest-ranking users are displayed first. # du -s * | sort -rn Log files expand over time, users don’t clear up their files, spooling folders load up, and system files and processes go crazy and fill up a disc. On a system disc, there are a few particularly useful spots to keep an eye on. ● Spooling directories—/var/spool ● Log files—/var/adm or /var/logs ● User home directories—/home or /usr/people ● Temporary areas—/tmp or /usr/tmpd ● Nonjournal filesystems—/lost+found Keep an eye out for the following places on systems with numerous discs and partitions: ● Temporary areas. ● Spooling areas that are linked from /var/spool. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

251 

This simple script watches a log file for specified problems or messages and sends **Notes** an email to a predefined address when they occur. #! /bin/sh touch /tmp/sys.old while [ 1 ] do grep ERROR /var/adm/SYSLOG > /tmp/sys.new FOUND=`diff /usr/tmp/sys.new /tmp/sys.old` if [ -n “$FOUND” ]; then Mail -s “ALERT ERROR” admin@rocket.ugu.com < /tmp/sys.new mv /tmp/sys.new /tmp/sys.old else sleep 10 fi done **Monitoring Core Files** It’s critical to keep an eye out for core files if you don’t want to squander disc space. Get rid of them if the user doesn’t require them. Syntax find dirname [-xdev] [-local] [-mount] [-name file] expression There are several choices available when using the locate command. One can prevent the search command from stretching across other filesystems, including those mounted through NFS. Check your man pages to find which one your flavour is using. The -x, -xdev, -local, and -mount parameters are allowed for this function. By using standard out, find all the core files on the local root filesystem that haven’t been read in three days and show them. # find / -xdev -name core -atime +3 -print If it is decided that removing any and all core files is safe in your environment, find can run the delete command on the core files it discovers. #find / -local -name core -exec rm -f { }  ‘;’ Find looks locally on the system for the file named core in this version of the programme. If one is discovered, it is saved in a buffer, and the rm command is then run on the file in the buffer. This will go on until the find command has finished its search. This can be added to the crontab and executed nightly. The crontab entry would be as follows: 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

252 

001 001 15 12 * * * find / -local -name core -exec rm -f { }  ‘;’ **Notes** 002 002 Core files can be stored in a variety of locations across the system. Each location where the core files are stored can be examined individually to determine whether the file should be destroyed immediately. When memory is spilled to a core file, it might be placed in the user’s home directory, the application’s directory, or the root directory. User Home Directory:Some programmes bind themselves to the directory of the user who runs the programme. When the core file is dumped, it is saved in the user’s home directory. Before removing the core file, double-check that the user no longer needs it. She could be having issues with the application and dealing with a vendor who requires the core file to fix the issue. In truth, 9 out of 10 users will never require the core file, and half of them will have no idea what it is or how it was developed. They believe it is a core file that the system uses as part of their account, therefore they leave it in their personal folders. Application Directory:When daemons crash, the application can trap the signal and write the core file to a preset directory established by an environment variable the application is aware of. Vendors occasionally do this so that they can notify users where they may find the essential maintenance and support files to assist them solve problems. Users of the programme may be collaborating with the vendor to remedy any issues they are experiencing. Before deleting these files, you might wish to doublecheck with them. Root Directory:The essential files that wind up in the root directory should either be moved and evaluated, or they should be eliminated entirely. When an application running as root exits with a QUIT signal, or when the operating system crashes hard due to a memory parity problem or other hardware failures on specific BSD systems, core files are saved here. You might wish to use the strings command to extract any helpful information from these core files because they are binary files. Because these can be quite large, you should pipe the command to a larger number of them. **Monitoring Crash Files** Crash files are created in crash directories that have already been set up on the system to aid in the diagnosis of problems when a system crashes. **5.1.5 Ensuring System Security** Time spent on computers, as well as information (data) held on computers, are significant resources that must be safeguarded. Security is a critical component of any multiuser system, such as Unix. The two most significant factors that are thought to be necessary for system security are ● Preventing unauthorised users from getting access to the system. ● Even authorised users are prevented from interfering with system or other user’s files. 

Amity Directorate of Distance & Online Education 

253 

##### **Unix Operating System and Shell Programming** 

Unix has a variety of security features built in. The password security method is **Notes** the most basic, oldest, and most extensively used security mechanism today. Another option is to limit individual users’ capabilities by forcing them to use a modified version of the normal shell. Important and highly sensitive individual files can be made secure using a command known as the crypt command. File permissions, user and group IDs, and other security features are also available. Taking backups of all critical files and storing them in a secure location is sometimes regarded a security measure, despite the fact that it appears to be non-technical. In the next sections, we’ll go through a few of these techniques. **Password Security: /etc/passwd and /etc/shadow Files** Passwords are just keys that can be used to log into a system. Even now, the concept of guaranteeing security by issuing unique passwords to each individual user is one of the oldest and most frequently accepted procedures. No one is allowed to use a system without knowing and recording all of his or her personal information. These days, two unique files called /etc/passwd and /etc/shadow are used to maintain password security. The next paragraphs provide an overview of these two files. 

concept of guaranteeing security by issuing unique passwords to each individual user is one of the oldest and most frequently accepted procedures. No one is allowed to use a system without knowing and recording all of his or her personal information. These days, two unique files called /etc/passwd and /etc/shadow are used to maintain password security. The next paragraphs provide an overview of these two files. /etc/passwd File  during the creation of a user account, the whole information about the user is gathered and recorded in a separate file called the /etc/passwd file. Any user can view this file, but only the superuser can edit it. On this file, each user will have a line dedicated to him or her. These lines are made up of seven fields separated by colons on either side (:). The line after that shows the basic format of each line, followed by an explanation of each field. user: password : UID : GID : comment : home : shell The purpose of each field is listed below. user: The user’s login name is stored in this field. password: The password in encrypted form is stored in this field. An asterisk (*) in this field indicates that this user or login name is not allowed to log in to the system. The presence of an x in this column indicates that the encrypted password is stored in a different file known as the shadow file, which will be located in the same directory as the etc directory. UID: The user’s numerical ID is stored in this field. GID: The user’s default group ID is stored in this field. A user can belong to many groups. comment: This field is used to store descriptive comments (such as the user’s full name, address, and so on). This information is used by several commands, such as finger. GECOS is another name for this field. home: The absolute pathname to the user’s home directory is stored in this field. shell: The information about the user’s shell or command interpreter is stored in this field. When a user logs in, he or she is automatically logged into this shell. Two typical examples are given below, each with a brief explanation. 1. mgv:x:110:254:venkateshmurthy, hassan:/home/mgv: /usr/bin/sh 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

254 

mgv is the user in this case. The x in the second field indicates that the password **Notes** is stored in the /etc/shadow file, which is a different file. The GID is 254 and the UID is 110. The fifth field contains further details on the user mgv. As previously stated, commands like finger make advantage of this information. Mgv’s shell is /usr/bin/sh, and his login or home directory is /home/mgv. 2. agk:*:120:254:A geethakiran:/home/agk:/usr/bin/rsh agk is the user in this case. The * in the second field denotes that anyone with this username will be unable to access the system. If necessary, the system administrator can utilise this feature to prevent particular usernames from being used. Clearly, the UID is 120, the GID is 254, the fullname is A geethakiran, the home directory is /home/ agk, and the users shell is rsh. The file /etc/shadow As previously stated, the second field of a /etc/ passwd file stores an encrypted version of a user’s password. Previous experience has demonstrated that any user may readily obtain these encrypted passwords (as /etc/ passwd is publicly accessible) and decode them with moderate effort. As a result, storing a password in the /etc/passwd file, even in encrypted form, is not a secure practise. The encrypted password is now commonly stored in a separate file called / etc/shadow, which can only be read and updated by the superuser. The /etc/shadow file will also contain some additional password information. It for example, keeps track of password expiration dates. Every user has a line in this file that corresponds to him or her, just like in the /etc/passwd file. As demonstrated below, a line in the /etc/shadow file comprises eight fields. These fields are also separated by a colon (:). user:coded_passwd:last_change:min_days:max_days:warn_days:disable_in:e xpire_date rsh: The Restricted Shell A standard shell gives all users the ability to navigate the file system, execute as many commands as they like, change environment variables, and so on. If a user’s privileges are to be restricted for some reason, the user is given a version of the regular shell with limited or restricted capabilities. The restricted shell (rsh) is a sort of shell that is accessible with practically all Unix versions. rsh is an executable application that can be found in the /bin directory, just like sh. The rsh grants a user the bare minimum of privileges on the system. The constraints that anrsh user is subjected to are as follows: ● Only the user’s HOME directory is accessible to him or her. To put it another way, the user is unable to change the directory to any other directory on the system. ● The PATH variable’s value cannot be changed by the user. As a result, the user can only access files that are located in the system administrator’s specified path. If the PATH variable is set to /bin, the user will be unable to run commands whose executables are located in /usr/bin or /etc. ● The redirection operators > and >> cannot be used to create new files or append to existing ones. Users that are either beginners or new to the organisation are granted rsh. The rsh command is used to reduce a user’s privileges for security concerns. A user’s rights are truly limited by using the rsh shell as his or her working shell. This is accomplished by 

Amity Directorate of Distance & Online Education 

255 

**Unix Operating System and Shell Programming** 

**Notes** 

adding anrsh entry to the last field of the corresponding line in the user’s /etc/passwd file during account creation, as illustrated below. 

#### agk:x:120:254:A geethakiran:/home/agk:/usr/bin/rsh 

When the above line is added to the user agk’s  /etc/passwd file, the restricted shell becomes the user’s primary shell as soon as he or she logs in. 

#### **The crypt Command: File Encryption** 

This command is used to keep particular files safe from everyone, even the superuser. This command reversibly modifies each character in the target file, allowing the original file to be recovered at a later time. Simple substitution is used in the encoding process. For example, in a file, the letter A is converted to ~, the letter B to ^, and so on. Actually, this command employs a key to scramble its standard input and send it to the standard output as unreadable text. The crypt command can be used to encrypt and decrypt data. In fact, to decode an encrypted file, one must utilise the same key that was used to encrypt it in the first place. As previously stated, this command encrypts and decrypts data using a key, similar to how a password is used. This crucial key might be provided interactively when the crypt command asks for it, or it could be used immediately on the command line. Some instances are provided below. The following command encrypts a file named sample with the key abc and saves the encrypted version of the input file in a file called sample. crypt. $crypt abc< sample >sample.crypt After encrypting a file as shown above, the original file must be removed using a programme like rm. The crypt command is used to decrypt the encrypted file, as indicated in the following command line. $crypt abc<sample.crypt> sample The way of explicitly providing the key in the command line has a disadvantage. Although this method is not often utilised, reviewing the history of instructions used can reveal the key. As seen in the following example, the crypt command can also be used without explicitly providing the key on the command line. When used in this manner, the crypt prompts the user for the key. At this time, the key input will not be repeated. $crypt < sample >sample.crypt key $ **Summary** ● A superuser on a Unix system is a user who has full access to all files and commands. The superuser’s account has the username root. Many administrative operations and commands necessitate superuser privileges. You can become a superuser in one of two methods. The first option is to log in as root to the console. The second method is to use su after logging in with a different username. 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

256 



<!-- Start of picture text -->
Amity Directorate of Distance & Online Education<br><!-- End of picture text -->

● A system administrator’s ability to update the attributes of any file, regardless of **Notes** permissions, is crucial. An administrator can also use the rm command to delete files and start or stop processes. That is, he is exempt from file or process ownership restrictions. ● The df (disc free) programme is used to determine how much disc space a file system has available. If no file system is supplied, this command displays the total amount of free space on all file systems. ● The du (disk usage) programme is used to determine how much disc space each subdirectory and file in a current directory have consumed. This command generates reports in terms of the blocks used by default. ● The following two facts can be deduced from the discussion in this section. a) The du and df commands provide information about the amount of memory space available and used. b) With compression commands, memory space is actually saved directly on the storage location. ● Bootstrapping is how a computer starts. On startup, the computer does a selftest and loads a boot programme from the hard drive. Initiates, initialises, and initiates the system processes after installing the kernel and providing control to it. The kernel also schedules processes, manages physical and virtual memory, and performs hardware diagnostics. ● UNIX and Linux shutdown used to be very sensitive. Modern systems are less susceptible, especially with a sturdy filesystem, but it’s still best to gracefully exit. Incorrect shutdown can cause little annoyances to major catastrophes. Unterminated databases are prone to corruption and integrity issues. ● Many problems with consumer-oriented operating systems can be solved by rebooting the system. Because UNIX issues are more complex, restarting is only useful in certain situations. ● Rebooting is required whenever you change a startup script or make significant system changes. If you don’t find an issue for several weeks, you won’t remember your most recent adjustments. ● A standard shell gives all users the ability to navigate the file system, execute as many commands as they like, change environment variables, and so on. If a user’s privileges are to be restricted for some reason, the user is given a version of the regular shell with limited or restricted capabilities. **Glossary** ● Remove User: To delete/remove an existing user account, we use the userdel command ● Changing password: It is recommended that login passwords be changed at regular intervals to avoid the potential of unwanted access to files. The command for changing the password is passwd. ● The df Command: The df (disc free) programme is used to determine how much disc space a file system has available 

257 

**Unix Operating System and Shell Programming** 

- The du Command: The du (disk usage) programme is used to determine how **Notes** 

- much disc space each subdirectory and file in a current directory have consumed. 

- ● rsh: The Restricted Shell ● The crypt Command: This command is used to keep particular files safe from everyone, even the superuser. 

- ● Bootstrapping: Bootstrapping is the process of starting a computer ● -d homedirectory: It refers to the home directory for the new account. ● -g groupname: It refers to the group name or ID (GID) to which the new user will belong. 

- ● -s shell: It refers to the default shell for the new account. ● Userid: It refers to the unique user ID (UID) of the new user. ● Umount: The command umount Unmounting is the process of separating a file system from a unified file system. 

- **Check Your Understanding** 1. _ _ _ _ _ is often known as a system administrator. a. Naïve user b. New user c. Old user d. superuser 

- 2. The _ _ _ _ _ _command is used to create a new user account. a. useradd b. exit c. del d. none of the above 

- 3. To delete/remove an existing user account, we use the _ _ _ _ _command: a. useradd b. userdel c. both a and b d. passwd 

- 4. The command for changing the password is_ _ _ _ _ _ _. a. userdel b. useradd c. remove d. passwd 

- 5. _ _ _ _ _ _ _is the process of starting a computer. 

**Notes** 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

258 

||a.<br>|Bootstrapping<br>|
|---|---|---|
||b.<br>|Shut down<br>|
||c.<br>|Reboot<br>|
||d.<br>|Sleep mode<br>|
|6.<br>|The<br>|_ _ _ _ _ __ command can be used to encrypt and decrypt data<br>|
||a.<br>|Rsh<br>|
||b.<br>|Crypt<br>|
||c.<br>|Passwd<br>|
||d.<br>|Umount<br>|
|7.<br>|The             i    i i<br>syst<br>|command _ _ _ _ _ _ is used for separating a file system from a unified file<br>em.<br>y|
||a.<br>|Umount<br>|
||b.<br>|Rsh<br>|
||c.<br>|Crypt<br>|
||d.<br>|None of the above<br>|
|8.<br>|_ _       i<br>|_ _ It forcibly unmounts the file system.<br>|
||a.<br>|–f<br>|
||b.<br>|–a<br>|
||c.<br>|–u<br>|
||d.<br>|–m<br>|
|9.<br>|Whi<br>|ch command is used by the user to change their login password in Unix?<br>|
||a.<br>|cp<br>|
||b.<br>|man<br>|
||c.<br>|reset<br>|
||d.<br>|passwd<br>|
|10.           i<br>|Whi          i<br>|ch command is used to change the permissions of a file?<br>|
||a.<br>|chmod<br>|
||b.<br>|ch<br>|
||c.<br>|chown<br>|
||d.<br>|chgrp<br>|
|**Ex**<br>|**ercis**<br>|**e**<br>|
|1.<br>|Wh<br>|at do you mean by system administrator?<br>|



# **Notes** 

**Exercise** 1. 2. 3. 4. 

2. How to add and remove users? 

3. How to change password? 

4. What do you mean by disk management? 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

259 

5. How to start and shut down the system? **Notes** 

6. How to mount and unmount the file system? 7. How to Monitor System Usage? 8. How to Ensure System Security? **Learning Activities** 1. What is the role of system administrator according to you? 2. How you do disk management in linux and windows? **Check Your Understanding - Answers** 1. d 2. a 3. b 4. d 5. a 6. b 7. a 8. a 9. d 10. a 

**Further Readings and Bibliography:** 1. UNIX and Linux System Administration Handbook: UNIX Linux Syste Admin Han_5, Evi Nemeth, Garth Snyder, Ben Whaley, Trent Hein, Dan Mackin 

2. Linux Administration: The Linux Operating System, by Jason Cannon 3. Linux Administration Handbook, Evi Nemeth, Garth Snyder, and Trent Hein 4. Vi Editor Pocket Reference, by Arnold Robbins 5. Learning the vi and Vim Editors, by Arnold Robbins and Linda Lamb 6. Vi IMproved, Vim, by Steve Oualline 7. Linux Command Line and Shell Scripting Bible, by Christine Bresnahan and Richard BLUM 

8. Classic Shell Scripting: Hidden Commands that Unlock the Power of Unix, by Arnold Robbins and Nelson H. F. Beebe 

9. Unix Power Tools, Tim O’Reilly 10. Mastering Linux Shell Scripting: A Practical Guide to Linux Command-line, Bash Scripting, and Shell Programming, 2nd Edition, Andrew Mallett and Mokhtar Ebrahim 

Amity Directorate of Distance & Online Education 

**Unix Operating System and Shell Programming** 

260 

11. Classic Shell Scripting: Hidden Commands that Unlock the Power of Unix, Arnold Robbins and Nelson H. F. Beebe 

12. The Linux Command Line, 2nd Edition: A Complete Introduction, William Shotts 13. A Practical Guide to Linux Commands, Editors, and Shell Programming, Mark G. Sobell 

14. Learning the bash Shell, Book by Cameron Newham 15. Linux Command Line and Shell Scripting Bible, Christine Bresnahan and Richard BLUM 

16. How Linux Works: What Every Superuser Should Know, by Brian Ward 17. UNIX: The Complete Reference, Second Edition, Rachel Klee, Douglas A. Host, Richard R. Rosinski, Kenneth H. Rosen 

# **Notes** 

Amity Directorate of Distance & Online Education 

