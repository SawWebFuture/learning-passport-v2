declare @courseid int
set @courseid = 3
insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Unit V: Transmission Control Protocol(TCP) Overview' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-TRNP03-tcp-overview.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Unit V: Connection Management' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-TRNP04-tcp-conn-mgmt.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Unit V: TCP Congestion Control - Overview' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-TRNP05-tcp-congestion-control-overview.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Unit V: TCP Congestion Control Mechanisms' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-TRNP06-tcp-cong-control-mech.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Unit V: TCP Versions: Tahoe and Reno' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-TRNP07-tcp-tahoe.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Introduction: Goals' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-INTRO-goals.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Introduction: History' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-INTRO-history.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Introduction: Intern-layer communication' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-INTRO-Inter-layer-communication.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Introduction: Motivation' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-INTRO-Motivation.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Introduction: OSI' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-INTRO-OSI.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Physical Layer: Components' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-PHY-components.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Physical Layer: Encoding' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-PHY-encoding.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Physical Layer: Theory' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-PHY-theory.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Data Link Layer: Framing' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LINK01-framing.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Data Link Layer: Error Control' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LINK02-error-control.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Data Link Layer: Error Detection' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LINK03-error-detection.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Data Link Layer: Reliable Data Transfer' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LINK04-Reliable-Data-Transfer.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Data Link Layer: Sliding Window Protocols' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LINK05-sliding-window.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Data Link Layer: Overview' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LINK06-mac.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Data Link Layer: Aloha' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LINK07-aloha.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Data Link Layer: Ethernet Overview' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LINK08-ethernet.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Data Link Layer: CSMA/CD' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LINK10-csma-cd.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Data Link Layer: Token Ring' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LINK11-token-ring.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Data Link Layer: Switching' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LINK12-switching.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Data Link Layer: Packet Switching' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LINK13-packet-switching.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Data Link Layer: Ethernet Switching' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LINK14-Ethernet-switching.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Data Link Layer: Spanning Tree Protocol' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LINK15-spanning-tree.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Network Layer: Network layer-Service Model' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-NET01-network-layer-service.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Network Layer: Inside A Router' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-NET02-inside-router.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Network Layer: Internet Protocol IP' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-NET03-IP-packet-format.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Network Layer: Addressing and forwarding' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-NET04-addressing-forwarding.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Network Layer: Address Space Utilization' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-NET05-addressing-problems.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Network Layer: Obtaining IP Addresses' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-NET06-obtaining-addresses.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Network Layer: Supporting Protocols' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-NET07-supporting-protocols.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Network Layer: Routing Overview' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-NET08-routing-overview.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Network Layer: Distance vector Routing Algorithm' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-NET09-distance-vector.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Network Layer: Distance vector Algorithm- Problems' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-NET10-distance-vector-issues.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Network Layer: Link State Routing Algorithm' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-NET11-link-state.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Network Layer: Interdomain Routing Border gateway Protocol (BGP)' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-NET12-bgp-part1.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Network Layer: BGP Part 2' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-NET13-bgp-part2.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Network Layer: SUMMARY SO FAR' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-NET14-summary-so-far.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Transport Layer: Transport Layer-Overview' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-TRNP01-transport-overview.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Transport Layer: User Datagram Protocols-UDP' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-TRNP02-udp.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Transport Layer: Transmission Control Protocol(TCP) Overview' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-TRNP03-tcp-overview.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Transport Layer: Connection Management' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-TRNP04-tcp-conn-mgmt.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Transport Layer: TCP Congestion Control - Overview' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-TRNP05-tcp-congestion-control-overview.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Transport Layer: TCP Congestion Control Mechanisms' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-TRNP06-tcp-cong-control-mech.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Transport Layer: TCP Versions: Tahoe and Reno' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-TRNP07-tcp-tahoe.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Application Layer: Application layer-Overview' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-APP01-application-layer-overview.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Application Layer: Domain Name Service (DNS)' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-APP02-dns-arch.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Application Layer: Electronic mail (Email)' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-APP04-email-arch.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Application Layer: Email Protocols' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-APP05-email-protocols.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Application Layer: Web Architecutre- The world wide web (www)' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-APP06-web-arch.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Application Layer: Web Format' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-APP07-web-format.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Application Layer: Web caches' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-APP08-web-caches.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Application Layer: Web Cookies' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-APP09-web-cookies.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Application Layer: FTP Protocol' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-APP10-ftp.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'LAB: Overview' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LAB-overview.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'LAB: Socket Programming' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LAB-socket-programming.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'LAB: NS2' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LAB-ns2.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Data Link Layer: functions - framing (by Prof. Ranjani Parthasarathi)' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-LINK16-part1-framing-rp.mp4')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Introduction: Terminology' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-INTRO-Terminology-Slides.pdf')
insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1)



