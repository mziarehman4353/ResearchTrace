"""Summarize the local ResearchTrace CSV; writes an aggregate figure."""
from pathlib import Path
import sys
import pandas as pd
import numpy as np
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from scipy.stats import t

def summarize(x):
    x=x.dropna()
    return len(x),x.mean(),x.std(),x.median(),tuple(x.quantile([.25,.75]))

data=pd.read_csv(sys.argv[1])
assert data.participant_id.is_unique
included=data.loc[data.consent_given.eq(1)&data.eligible.eq(1)].copy()
print("Screening",len(data),len(included))
for column in included.columns[3:13]:
    print(column,included[column].value_counts().sort_index().to_dict())
print("Session",summarize(included.total_session_minutes))
scores={}
sus=included.filter(regex=r"^sus_\d+$").dropna()
assert sus.columns.tolist()==[f"sus_{i}" for i in range(1,11)]
scores["SUS"]=2.5*((sus.iloc[:,::2]-1).sum(axis=1)+(5-sus.iloc[:,1::2]).sum(axis=1))
for prefix in ["tam_perceived_usefulness","tam_perceived_ease_of_use","tam_behavioral_intention"]:
    block=included.filter(regex=f"^{prefix}_").dropna()
    scores[prefix]=block.mean(axis=1)
for name,score in scores.items():
    n,mean,sd,median,quartiles=summarize(score)
    print("Scale",name,n,mean,sd,median,quartiles,"CI",t.interval(.95,n-1,loc=mean,scale=sd/np.sqrt(n)))
print("SUS available item counts",included.filter(regex=r"^sus_").count(axis=1).value_counts().sort_index().to_dict())
for j,c in enumerate(included.filter(regex="_completion$")):
    task=c.removesuffix("_completion")
    group=included if j<5 else included.loc[included.used_unity_environment.eq(1)]
    vals=group[[task+"_"+k for k in ["completion","time_seconds","errors","assistance"]]]
    print(task,int(vals.iloc[:,0].sum()),int(vals.iloc[:,0].count()),summarize(vals.iloc[:,1]),vals.iloc[:,2].sum(),vals.iloc[:,2].count(),vals.iloc[:,3].sum(),vals.iloc[:,3].count())
names=["Organizes research","Identifies dataset origins","Links claims and evidence","Clarifies configuration","Helps interpret results","3D supports understanding","Web–Unity link is meaningful","Useful for research education","Intention to use","Encourages transparent records"]
means=[]
ns=[]
for j,c in enumerate(included.filter(regex="^researchtrace_perception_")):
    group=included.loc[included.used_unity_environment.eq(1)] if j in (5,6) else included
    vals=group[c].dropna()
    print("Perception",names[j],len(vals),vals.mean(),int(vals.ge(4).sum()))
    means.append(vals.mean())
    ns.append(len(vals))
for c in included.columns[-5:]:
    group=included.loc[included.used_unity_environment.eq(1)] if c=="virtual_environment_help_and_why" else included
    print(c,group[c].value_counts().to_dict())

fig,ax=plt.subplots(figsize=(5.0,3.25))
pos=np.arange(len(names))
ax.axvline(3,color="#aaa",ls="--",lw=.8)
ax.scatter(means,pos,color="#126566",s=27,zorder=3)
for i,(m,n) in enumerate(zip(means,ns)):
    ax.text(m+.09,i,f"{m:.2f} ({n})",va="center",fontsize=8)
ax.set_yticks(pos,names,fontsize=8)
ax.invert_yaxis()
ax.set_xlim(1,5)
ax.set_xticks(range(1,6))
ax.tick_params(length=0)
ax.set_xlabel("Mean item score on the 1–5 scale (respondents in parentheses)",fontsize=8)
ax.grid(axis="x",color="#ddd",linewidth=.55)
for spine in ax.spines.values():
    spine.set_visible(False)
fig.tight_layout()
fig.savefig(Path(__file__).with_name("perceptions.pdf"),bbox_inches="tight")
