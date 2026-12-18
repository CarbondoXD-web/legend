# 工程知识与 KPI 公式

先确定统计边界，统一秒/分钟/小时、m/mm、kW/W、kWh/J。下列为工程常用基本关系，具体设备额定值、边界条件和标准由现场题目、手册或可靠数据确定。公式分母为零时标为 N/A。

## 流程、产能、调度

| 指标/约束 | 公式（常用定义） | 使用要点 |
| --- | --- | --- |
| 吞吐量 | 完成合格数 / 观测时间 | 件/h；说明订单与起止时间、在制品是否计入 |
| 批次完工时间 Makespan | max(各任务完成时间) − 批次起点 | 越小越好；比较相同订单且全部完成 |
| 流动时间、等待 | 完成−进入；等待=队列等待时间累计 | 记录各工序，等待与有效作业分别统计 |
| 瓶颈理论容量 | 3600×并行设备数 / 单件服务时间(s) | 串联系统取最低工位容量，理想无损，实测另计 |
| 资源利用率 | 资源忙碌时间 / 可用观测时间 | 维护停机、堵塞、等待分类，说明统计口径 |
| Little 定律 | 平均在制品 L = 平均流率 λ × 平均逗留时间 W | 长期稳定系统、同一边界、同一实体集合，不能把任意单次瞬态代入 |
| 按期率 | 按期完成订单 / 应交付订单 | 逾期未完成也计入应交付分母 |
| 调度约束 | 下一工序开工 ≥ 上一工序完成；同资源占用不重叠 | 可加维护、搬运、换型、人员和工装约束 |
| 库存守恒 | 期末=期初+入库−出库+净调整 | 记录报废/返工、在途与占位；防止重复领料 |

常见派工基准：FIFO（先到先做）、SPT（优先短工时）、EDD（优先早交期）、最早可用设备。各有适用目标和限制。可由小规模启发式逐步扩展，不保证所有有约束问题的全局最优。

参考 [MIT 生产流与产能讲义](https://ocw.mit.edu/courses/15-772j-d-lab-supply-chains-fall-2014/1dd429bbbdc60f253a127439dada6ef2_MIT15_772JF14_Lec06.pdf)、[Google OR-Tools Job Shop](https://developers.google.com/optimization/scheduling/job_shop)、[SimPy 共享资源](https://simpy.readthedocs.io/en/stable/simpy_intro/shared_resources.html)。

## 设备、质量、异常

- 可用率 A = 运行时间 / 计划生产时间；性能效率 P = 理想单件周期×总加工件数 / 运行时间；质量率 Q = 合格件数 / 总件数；OEE = A×P×Q。多品种时用相应理想周期；三项按 0–1 计算再显示百分比。输入、停机口径不足时不能硬算。[OEE 公式](https://www.oee.com/calculating-oee/)
- 平均故障间隔 MTBF = 累计运行时间 / 故障次数（针对可修复设备）；平均修复时间 MTTR = 累计修复时间 / 已完成修复次数。说明故障定义及样本时间。
- 残差 r(t)=测量值−模型期望值；报警可用阈值、连续超限时间、滞回及数据有效性检查，参数要依据数据或明确为情景设定。
- 检测精确率 TP/(TP+FP)，召回率 TP/(TP+FN)，F1=2PR/(P+R)。分类不平衡时不要单看准确率，先界定正类是故障/异常，使用独立测试集。
- FMEA（失效模式及影响分析）：严重度 S、发生度 O、探测度 D；采用约定一致等级时 RPN=S×O×D。风险须结合实际失效后果复核。[ASQ FMEA](https://asq.org/quality-resources/fmea) · [泵监测论文 R06](Papers/README.md)

## 空间运动与搬运

- 位移、速度、加速度分别是 m、m/s、m/s²；一维匀加速时 v=v₀+at、s=v₀t+at²/2。受限速度/加速度的梯形或三角速度曲线比瞬间跳到目标位置更合理。
- 恒定减速度量级 a>0 时，理论制动距离 v²/(2a)，若有反应时间 tᵣ，加上 vtᵣ。真实制动受坡度、附着、制动性能和载荷影响，安全距离按真实规范确定。
- 路径图中，把距离或通行时间作为非负边权。BFS 适合等权图、Dijkstra 适合非负权、A* 使用不高估剩余成本的启发函数可保持最短路性质（实现需正确处理重复节点）。多车窄道冲突需预约/互斥、等待及释放。
- 机械臂先检查工作空间和夹爪可达性，设置真实抓取点和落位点；载荷必须有夹持/承载关系，工件不能穿过门板或围栏。吊装还要约束重心、额定载荷、碰撞及保持/失效。简单动画不能证明真实力学安全。

参考 [NetworkX 最短路径](https://networkx.org/documentation/stable/reference/algorithms/shortest_paths.html)、[OR-Tools 路由](https://developers.google.com/optimization/routing)。

## 能源、热与流体

| 工程量 | 基础关系 | 适用条件 |
| --- | --- | --- |
| 能耗 E (kWh) | Σ P(kW)×Δt(s)/3600 | 每个时间段平均功率或数值积分 |
| 单位能耗 | E/合格产出 | 对照需产量、质量、负荷与边界可比 |
| 运行用电 CO₂ (kg) | E(kWh) × 电力排放因子(kg/kWh) | 选用公布地区、年份及核算口径，避免混用产品生命周期因子 |
| 水箱液量 (m³) | V_next=V+(Q_in−Q_out)Δt | Q 使用 m³/s；考虑容量、溢流、低液位以及非正常工况 |
| 流量 Q | A×v（m³/s） | 截面平均速度、不可压缩流；管网还需压力损失与节点守恒 |
| 泵输入功率 | ρgQH/η（W） | 稳态不可压缩流，H 为总扬程(m)，η 为所用口径的效率；真实值据泵曲线 |
| 简化热平衡 | C×ΔT≈(P_in−P_out)Δt | 集总温度模型，C(J/K)、P(W)、温度差(K) |

提高效率不能以破坏业务、舒适度等约束为代价。数据不足时标注简化参数，具体工程选型依赖标准和设备手册。参考 [DOE 能源绩效指标](https://www1.eere.energy.gov/manufacturing/eguide/iso_step_2_7.html)、[EPA EPANET](https://www.epa.gov/water-research/epanet)、[OpenStax 功率](https://openstax.org/books/university-physics-volume-1/pages/7-4-power)、[OpenStax 伯努利方程](https://openstax.org/books/university-physics-volume-1/pages/14-6-bernoullis-equation)、[生态环境部电力排放因子发布信息](https://www.mee.gov.cn/ywdt/zbft/202601/t20260105_1139911.shtml)。

## 数据、实验与结果

- 数据表最好包括 timestamp、entity_id、state/event、value、unit、quality/source；统一仿真时钟与 UI，采集间隔和渲染帧率分开。
- 延迟=接收时刻−发送时刻（时钟同步）；消息成功率=成功接收有效消息/预期发送消息；过期/丢失数据有明确状态，断线恢复不重复提交命令。
- 指标越大越好时相对改善=(改进−基准)/基准×100%；越小越好则=(基准−改进)/基准×100%。基准为零时给绝对差，不算比率。
- 平均值=Σx/n；样本标准差=sqrt(Σ(x−平均值)²/(n−1))，至少两次样本才能计算。固定输入、随机种子成对比较。报告样本量、最小/最大值、波动、失败及未完成数。
- 时间序列训练/测试宜按时间分割，避免未来信息或标签泄漏。模拟数据必须说明来源和生成方法。
- 投资方案若涉及经济性，先列建模/传感/维护投入与可量化收益，做参数敏感性分析；无成本数据就不凭空报告回收期。[NIST 数字孪生经济性 R02](Papers/README.md)

参考 [NIST 实验设计](https://itl.nist.gov/div898/handbook/pri/section4/pri43.htm)、[国家标准全文公开系统](https://openstd.samr.gov.cn/bzgk/gb/index)。
