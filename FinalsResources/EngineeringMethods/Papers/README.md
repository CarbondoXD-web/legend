# 方法文献索引

2026-12-18 整理。按赛题选择，优先读方法框图、模型定义、约束、验证和局限。论文题名、作者、年份及 DOI 均可用于答辩引文。原 PDF 保持原样；下列导读是独立中文知识整理。

| ID | 文献与出版来源 | 本地/授权 |
| --- | --- | --- |
| R00 | Huang, J., Teng, Y., Liu, Q., Gao, L., Li, X., Zhang, C. & Xu, G. (2025). Leveraging large language models for efficient scheduling in Human–Robot collaborative flexible manufacturing systems. *npj Advanced Manufacturing*, 2, 47. [DOI](https://doi.org/10.1038/s44334-025-00061-w) | [原 PDF](R00-Huang-HRC-scheduling.pdf) · [CC BY-NC-ND 4.0](https://creativecommons.org/licenses/by-nc-nd/4.0/)；用于非商业教育研究、原样分享，署名及第三方图许可按原文 |
| R01 | Shao, G. (2021). Use Case Scenarios for Digital Twin Implementation Based on ISO 23247. NIST AMS 400-2. [DOI](https://doi.org/10.6028/NIST.AMS.400-2) | [原 PDF](R01-NIST-ISO23247-digital-twin.pdf) · NIST 美国联邦政府公开出版物，[NIST 版权说明](https://www.nist.gov/nist-research-library/library-faqs) |
| R02 | Thomas, D. (2024). Economics of Digital Twins: Costs, Benefits, and Economic Decision Making. NIST AMS 100-61. [DOI](https://doi.org/10.6028/NIST.AMS.100-61) | [原 PDF](R02-NIST-digital-twin-economics.pdf) · NIST 美国联邦政府公开出版物 |
| R03 | Wagner, S., Gonnermann, C., Wegmann, M., Listl, F., Reinhart, G. & Weyrich, M. (2024). From framework to industrial implementation: the digital twin in process planning. *Journal of Intelligent Manufacturing*, 35, 3793–3813. [DOI](https://doi.org/10.1007/s10845-023-02268-0) | [公开版本](https://hdl.handle.net/10419/313677) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)；未取得有效离线 PDF |
| R04 | Guiguet, A. & Pons, D. (2025). A Validation Framework for Bulk Distribution Logistics Simulation Models. *Logistics*, 9(1), 3. [DOI](https://doi.org/10.3390/logistics9010003) | [原 PDF](R04-Guiguet-Pons-logistics-validation.pdf) · CC BY 4.0 |
| R05 | Di, H. (2024). Design and research of automated warehouse simulation platform based on virtual visualization framework. *PeerJ Computer Science*, 10, e1809. [DOI](https://doi.org/10.7717/peerj-cs.1809) | [公开原文](https://pmc.ncbi.nlm.nih.gov/articles/PMC11636691/) · CC BY 4.0；未取得有效离线 PDF |
| R06 | Short, M. & Twiddle, J. (2019). An Industrial Digitalization Platform for Condition Monitoring and Predictive Maintenance of Pumping Equipment. *Sensors*, 19(17), 3781. [DOI](https://doi.org/10.3390/s19173781) | [原 PDF](R06-Short-Twiddle-pump-monitoring.pdf) · CC BY 4.0 |
| R07 | Cespedes-Cubides, A. S. & Jradi, M. (2024). A review of building digital twins to improve energy efficiency in the building operational stage. *Energy Informatics*, 7, 11. [DOI](https://doi.org/10.1186/s42162-024-00313-7) | [原 PDF（大学公开库版）](R07-Cespedes-Cubides-Jradi-building-energy.pdf) · CC BY 4.0 |
| R08 | Micai, V., Marsili, V., Mazzoni, F. & Alvisi, S. (2026). Toward Smarter Water Loss Management: Application of a Digital-Twin-Based Method for Leakage Localization. *Engineering Proceedings*, 135(1), 2. [DOI](https://doi.org/10.3390/engproc2026135002) | [原 PDF](R08-Micai-water-leak-localization.pdf) · CC BY 4.0 |
| R09 | Sargent, R. G. (2013). Verification and validation of simulation models. *Journal of Simulation*, 7, 12–24. [DOI](https://doi.org/10.1057/jos.2012.20) | 仅引用出版商页面 |

## 看哪篇、学什么

- **R00 人机协同调度**：初赛已有研究参考。关注工序、设备/人员以及动态分配约束的表达，比较调度策略和完工时间的方法。论文涉及领域微调 LLM 与演化搜索；如无训练数据、硬件与复现实证，可使用简单规则完成独立实验。初赛团队现有调度参考与论文算法的训练和验证范围不同。
- **R01 数字孪生架构**：先读框架、数据采集与应用场景。对照场景内工程实体、可观测参数、状态同步、模型和应用服务的边界，适合任意工业场景；ISO 23247 具体标准条款须另查标准原文。
- **R02 工程收益**：关注成本、收益、投资决策、不确定性。在作品最后为改进方案列明确的工况、成本和节省量，有数据再计算实际收益。
- **R03 工艺规划**：关注产品、过程、资源如何建立关联，尤其新产品变化时如何复用过程和设备参数。可借鉴数据建模方法，企业系统集成能力需据实呈现。
- **R04 仿真验证**：优先读方法及案例验证章节。工程物流参数不全时，逐项解释数据和假设，分别检查模型概念、程序行为与观察结果。用对照基准和证据建立可信度。
- **R05 仓储**：关注仓库库位分配、效率及货架稳定性之间的取舍。可迁移为简单储位/路径策略和可测指标，结构安全需另行核验。
- **R06 泵设备**：关注真实设备工况、低成本测量、模型估计、残差与故障检测。可以做虚拟传感器和趋势比较；模型参数、误报和故障标签要说明来源。
- **R07 建筑能源综述**：阅读监测、异常、控制优化、预测维修和备选工况的讨论。从已有案例中选择与抽题对象相符的输入、约束及对照指标。
- **R08 水网泄漏**：从管网模型和不同压力/流量工况理解异常监测与位置判断。模型需实际管网边界、用量和设备特性，仿真演示不能代替真实泄漏测试。
- **R09 验证与确认**：模型的概念是否正确、程序是否正确实现、数据是否可靠、模型输出是否符合实际用途。适用任何工程数字化场景。

## 方法手册与检索入口

这些是官方在线文档，供理解定义和实现接口；不复制整站内容。

| 主题 | 官方资源 |
| --- | --- |
| 需求、系统设计、测试 | [NASA 系统工程手册](https://www.nasa.gov/reference/systems-engineering-handbook/)、[NIST 数字孪生出版物](https://www.nist.gov/publications/use-case-scenarios-digital-twin-implementation-based-iso-23247) |
| 精益、质量和失效分析 | [ASQ 价值流图](https://asq.org/quality-resources/value-stream-mapping)、[ASQ FMEA](https://asq.org/quality-resources/fmea)、[ASQ 基本质量工具](https://asq.org/quality-resources/seven-basic-quality-tools) |
| 调度、离散事件、路径规划 | [OR-Tools Job Shop](https://developers.google.com/optimization/scheduling/job_shop)、[OR-Tools Routing](https://developers.google.com/optimization/routing)、[SimPy](https://simpy.readthedocs.io/en/stable/)、[NetworkX](https://networkx.org/documentation/stable/reference/algorithms/shortest_paths.html) |
| 实验、统计、数据质量 | [NIST 工程统计手册](https://itl.nist.gov/div898/handbook/)、[UCI 公开数据](https://archive.ics.uci.edu/) |
| 交通、水务、建筑仿真 | [SUMO](https://eclipse.dev/sumo/)、[EPANET](https://www.epa.gov/water-research/epanet)、[EnergyPlus](https://www.energy.gov/cmei/buildings/articles/energyplus) |
| 工程标准、论文检索 | [国家标准信息公共服务平台](https://std.samr.gov.cn/)、[Crossref](https://search.crossref.org/)、[OpenAlex](https://openalex.org/) |

[逐项来源、许可和文件校验值](../SourceIndex.csv)。保留作者和 DOI；在线引用核实原出版物，以实际现场采用方法及公开许可为准。
