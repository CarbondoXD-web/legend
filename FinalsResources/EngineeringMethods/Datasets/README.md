# 五套可离线取用的公开工程数据

以下文件由 [UCI Machine Learning Repository](https://archive.ics.uci.edu/) 发布，按原始归档解压，内部文件未改动。各数据集均为 [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)，引用作者、数据集与 DOI，并说明修改。在比赛工程中使用时必须注明来自公开样本，核查与实际题目是否同工况。

| ID | 文件目录 | 类型与确认记录数 | 推荐用途 |
| --- | --- | --- | --- |
| D01 | [AI4I-2020](AI4I-2020/) | 合成设备时序样本，10,000 条 | 设备异常、分类、仪表与阈值试验 |
| D02 | [Building-Energy-Efficiency](Building-Energy-Efficiency/) | 建筑能效模拟，768 个有效样本 | 设计参数与冷热负荷分析 |
| D03 | [Metro-Traffic-Volume](Metro-Traffic-Volume/) | 实际交通量观测，48,204 条 | 车辆到达/交通量预测和流量对照 |
| D04 | [Water-Treatment-Plant](Water-Treatment-Plant/) | 水处理厂历史观测，527 日记录 | 多变量记录、缺失处理、异常分析 |
| D05 | [Appliances-Energy](Appliances-Energy/) | 建筑设备能耗实际观测，19,735 条 | 能耗、温湿度趋势与用量分析 |

## D01 · AI4I 2020 Predictive Maintenance Dataset (2020)

[UCI 数据集介绍](https://archive.ics.uci.edu/dataset/601/ai4i) · [DOI 10.24432/C5HS5C](https://doi.org/10.24432/C5HS5C)；关联论文 S. Matzka (2020)。文件 ai4i2020.csv，空气/过程温度 K、转速 rpm、扭矩 N·m、工具磨损 min，以及 Machine failure 和五个故障类型标签。故障标签用作目标，不用于输入预测自身。人工合成参数与阈值应视为样本设定；真实设备报警需现场数据。

## D02 · Energy Efficiency

Tsanas, A. & Xifara, A. (2012), UCI。[数据集介绍](https://archive.ics.uci.edu/dataset/242/energy+efficiency) · [DOI 10.24432/C51307](https://doi.org/10.24432/C51307)。文件 ENB2012_data.xlsx，模拟不同建筑形态、面积、朝向与玻璃面积分布，共八个输入、采暖和制冷负荷两个输出。仅取有完整数值的记录；标准化数值前查原数据说明，输出单位需按原研究或题目核实。可做单变量对比和多变量敏感性分析，不把模拟值当实际电表读数。

## D03 · Metro Interstate Traffic Volume

Hogue, J. (2019), UCI。[数据集介绍](https://archive.ics.uci.edu/dataset/492/metro+interstate+traffic+volume) · [DOI 10.24432/C5X60B](https://doi.org/10.24432/C5X60B)。文件 Metro_Interstate_Traffic_Volume.csv.gz（用 7-Zip 或 Python gzip 打开）。美国 I-94 西向路段 2012–2018 小时级交通量、天气和节假日。清洗重复时刻、核对气温单位，使用时间顺序划分验证；不要把此路段观测当武汉或比赛现场实况。

## D04 · Water Treatment Plant

Poch, M. (1993), UCI。[数据集介绍](https://archive.ics.uci.edu/dataset/106/water+treatment+plant) · [DOI 10.24432/C5FS4C](https://doi.org/10.24432/C5FS4C)。保留 water-treatment.data、water-treatment.names、Index。原始数据共 527 行，每行日期标识加 38 项变量，实查 591 个问号缺失标记。按原 .names 中变量说明导入，保留原始秩序，先处理缺失并声明规则；缺失值不直接填 0。无赛题专用故障标签时仅做探索性监测和经过定义的异常试验。

## D05 · Appliances Energy Prediction

Candanedo, L. (2017), UCI。[数据集介绍](https://archive.ics.uci.edu/dataset/374/appliances+energy+prediction) · [DOI 10.24432/C5VC8G](https://doi.org/10.24432/C5VC8G)。文件 energydata_complete.csv，10 min 采样约 4.5 月，Appliances 和 lights 为 Wh 能量值，室内外温度、湿度、气象等记录。rv1/rv2 是随机辅助变量。用日期有序切分，按 Wh 能量累计时换算 kWh。数据来自特定低能耗建筑，不宜外推至任意工业厂房。

逐文件下载来源与 SHA-256 见 [SourceIndex.csv](../SourceIndex.csv)。
