# Introduction 
USR MIS is a web & Mobile based information system that supports the registration of vulnerable 
populations in the country to help various social protection programmes select and provide social 
protection services to the beneficiaries. The table below describes the USR MIS Modules.

## USR Modules

| Module                  | Description                                                              |
|-------------------------|--------------------------------------------------------------------------|
| Household Registration  |This module supports the household registration workflow of the USR. The module includes a standardised/harmonised data form based on the USR-CRT to collect household data. The module will support a mobile application for household registration that will operate in online/offline modes. The module will include data collection, Task Distribution, Data Transmission, Quality assurance and Work Approval.|                                               
| Updates Management      | This module supports the updates workflow of the USR. The module includes 							a standardised data capture form to manage the changes to the household 							details. The module supports both mobile and web components and a workflow based on the programme rules and typology of updates, such as changes in household member details, death of household members, and members joining a household.|
| Grievance Management    | The module provides a responsive complaint and feedback mechanism that 							will support USR to capture complaint details, track progress, follow-up, and 							resolve complaints through defined USR workflows. This includes web forms and associated workflows to capture the complaint details, associated workflow, and synchronisation mechanism with the USR MIS for exchange of		the data between mobile and web application.                               |
| Data Sharing and Requests Management     | This module supports the data requests workflow of the USR. The module 	enables partners to register and interact with the USR MIS to request aggregated and non-aggregated data. Once the request is approved, partners can download specific data sets based on multiple filter/query options.      |
| Feedback module         | This module receives updated individual records of enrolled beneficiary’s data						from various SP programme and appends on the enrolment data onto a USR	household record |
| Monitoring, Evaluation and Reporting	  | This is a powerful tool for analysis of the USR data. This module provides functions to display USR information in a tabular format that may be sorted,		filtered, and extracted as detailed reports. It also provides a function to create 	customised dashboards to provide a near real-time snapshot of monitoring information. The module also provides mapping layers for robust planning and reporting indicators in three-dimensional format (longitude, latitude, and elevation).|           
| Settings & Configuration Management     | This module enables an authorised user to maintain the master parameters 	and settings to manage the USR MIS modules. To configure user & permissions management and other settings related to the security of the USR. Additionally, the module allows separation of configuration dependencies from the core source code, allowing for robust and secure control and versioning on configuration metadata.           |
| Biometrics |The biometrics data collected shall serves two main purposes: identification and verification. The identification process shall involve comparing an individual's biometric template with a biometric database to answer the question, "Who is this person?" This shall involves matching facial images and fingerprints with those stored in the database to identify any matches. This method shall also help to identify duplicate registrations (deduplication) within the USR.
| Integrated Beneficiary Registry (IBR) | The USR will be enhanced to include an Integrated Beneficiary Registry (IBR) functionality, which aims to consolidate data on benefits received by beneficiaries across different programs. Currently, the USR has a functionality that receives enrolment updates from other social protection programs. However, a limitation of this functionality is that only programs that receive data from the USR can provide enrolment data.
| Third party validation control. |In order to ensure the accuracy of data collection, USR MIS shall be enhanced to include a third-party monitoring validation control function. This function shall be utilized by third-party teams responsible for validating the data collected by household registration teams. The objective of the 3rd Party validation stage of data collection is to carry out sample-based quality assurance of the data collected by Enumerators, and to identify areas where data should be re-collected due to poor quality.
| Workflow improvement  |The objective of this workstream is to conduct a thorough analysis of the existing USR workflows, identify any bottlenecks or inefficiencies, and subsequently implement necessary changes to streamline the processes. The ultimate goal is to optimize workflows and enhance overall efficiency.

1.	**Installation process**

- Request access to the source code
- Setup & pull the repo using either SSH keys or personal access token. Click here to [Learn more](https://docs.microsoft.com/en-us/azure/devops/repos/git/use-ssh-keys-to-authenticate?view=azure-devops) 

2.	**Software dependencies**
 .Net 8.0
 MS SQL
 .NET MAUI/BLAZOR
