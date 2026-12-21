using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZPlayerIteratorScoredStatReceivedFilterEntityData")]
	public class PVZPlayerIteratorScoredStatReceivedFilterEntity : PVZPlayerIteratorFilterEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZPlayerIteratorScoredStatReceivedFilter";
		public override dynamic Realm => Data.Realm;

		public PVZPlayerIteratorScoredStatReceivedFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

